using System.Text.Json;
using AuctionServer.Models;

namespace AuctionServer.Services
{
    public class AuctionService
    {
        // Danh sách sản phẩm (lưu trong RAM)
        private readonly List<Product> _products = new();

        // Lock object để thread-safe khi cập nhật sản phẩm
        private readonly object _lock = new object();

        // Timer đếm ngược mỗi giây (chỉ chạy khi có sản phẩm đang Active)
        private System.Threading.Timer? _timer;
        private bool _timerRunning;

        // ID tự tăng khi thêm sản phẩm
        private int _nextId = 1;

        // ===== Events =====
        public event Action<string>? OnLog;
        public event Action<List<Product>>? OnProductsUpdated;
        public event Action<Product, string>? OnAuctionEnded;
        public event Action? OnAllAuctionsCompleted;
        public event Action<Product>? OnAuctionStarted;

        // CRUD SẢN PHẨM - Admin thêm/sửa/xóa
        /// Thêm sản phẩm mới. durationMinutes = thời gian đấu giá (phút)
        public Product AddProduct(string name, string description, decimal startingPrice, int durationMinutes)
        {
            int durationSeconds = Math.Max(10, durationMinutes * 60);
            lock (_lock)
            {
                var product = new Product
                {
                    Id = _nextId++,
                    Name = name,
                    Description = description,
                    StartingPrice = startingPrice,
                    CurrentPrice = startingPrice,
                    Status = (int)ProductStatus.Pending,
                    RemainingSeconds = durationSeconds,
                    TotalDurationSeconds = durationSeconds,
                    Order = _products.Count + 1
                };
                _products.Add(product);

                OnLog?.Invoke($"📦 Đã thêm: [{product.Name}] - Giá: {startingPrice:N0} VNĐ - Thời gian: {durationMinutes} phút");
                return product;
            }
        }

        // Sửa sản phẩm (chỉ khi ở trạng thái Pending)
        public (bool Success, string Message) EditProduct(int id, string name, string description, decimal startingPrice, int durationMinutes)
        {
            int durationSeconds = Math.Max(10, durationMinutes * 60);
            lock (_lock)
            {
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                    return (false, "Sản phẩm không tồn tại!");

                if (!product.IsPending)
                    return (false, "Không thể sửa sản phẩm đang/đã đấu giá!");

                product.Name = name;
                product.Description = description;
                product.StartingPrice = startingPrice;
                product.CurrentPrice = startingPrice;
                product.RemainingSeconds = durationSeconds;
                product.TotalDurationSeconds = durationSeconds;

                OnLog?.Invoke($"✏️ Đã sửa: [{product.Name}] - Thời gian: {durationMinutes} phút");
                return (true, "Cập nhật thành công!");
            }
        }

        // Xóa sản phẩm (chỉ khi ở trạng thái Pending)
        public (bool Success, string Message) RemoveProduct(int id)
        {
            lock (_lock)
            {
                var product = _products.FirstOrDefault(p => p.Id == id);
                if (product == null)
                    return (false, "Sản phẩm không tồn tại!");

                if (!product.IsPending)
                    return (false, "Không thể xóa sản phẩm đang/đã đấu giá!");

                _products.Remove(product);

                // Cập nhật lại thứ tự
                ReorderProducts();

                OnLog?.Invoke($"🗑️ Đã xóa sản phẩm: [{product.Name}]");
                return (true, "Đã xóa!");
            }
        }

        // Cập nhật lại thứ tự Order cho các sản phẩm Pending
        private void ReorderProducts()
        {
            int order = 1;
            foreach (var p in _products)
            {
                p.Order = order++;
            }
        }

        // ĐẤU GIÁ TUẦN TỰ
        // Bắt đầu đấu giá sản phẩm tiếp theo trong hàng đợi.
        // Chỉ 1 sản phẩm Active tại 1 thời điểm.
        public (bool Success, string Message) StartNextAuction()
        {
            lock (_lock)
            {
                // Kiểm tra có sản phẩm đang active không
                var currentActive = _products.FirstOrDefault(p => p.IsActive);
                if (currentActive != null)
                    return (false, $"Sản phẩm [{currentActive.Name}] đang được đấu giá! Hãy đợi kết thúc.");

                // Tìm sản phẩm Pending tiếp theo (theo thứ tự Order)
                var nextProduct = _products
                    .Where(p => p.IsPending)
                    .OrderBy(p => p.Order)
                    .FirstOrDefault();

                if (nextProduct == null)
                    return (false, "Không còn sản phẩm nào chờ đấu giá!");

                // Chuyển sang Active - dùng thời gian riêng của sản phẩm
                nextProduct.Status = (int)ProductStatus.Active;
                nextProduct.RemainingSeconds = nextProduct.TotalDurationSeconds;
                nextProduct.CurrentPrice = nextProduct.StartingPrice;
                nextProduct.HighestBidder = "Chưa có";
                nextProduct.BidCount = 0;

                int mins = nextProduct.TotalDurationSeconds / 60;
                OnLog?.Invoke($"🔔 BẮT ĐẦU đấu giá: [{nextProduct.Name}] - Giá: {nextProduct.StartingPrice:N0} VNĐ - Thời gian: {mins} phút");
                OnAuctionStarted?.Invoke(nextProduct);

                // Bắt đầu timer nếu chưa chạy
                StartTimer();

                return (true, $"Bắt đầu đấu giá [{nextProduct.Name}]!");
            }
        }

        // Lấy sản phẩm đang được đấu giá hiện tại
        public Product? GetCurrentActiveProduct()
        {
            lock (_lock)
            {
                return _products.FirstOrDefault(p => p.IsActive);
            }
        }

        // XỬ LÝ BID
        // Chỉ cho phép bid sản phẩm đang Active.
        public (bool Success, string Message, Product? Product) ProcessBid(string username, int productId, decimal price)
        {
            lock (_lock)
            {
                var product = _products.FirstOrDefault(p => p.Id == productId);

                if (product == null)
                    return (false, "Sản phẩm không tồn tại!", null);

                if (!product.IsActive)
                    return (false, "Sản phẩm này chưa/không được đấu giá!", null);

                if (product.RemainingSeconds <= 0)
                    return (false, "Hết thời gian đấu giá!", null);

                if (price <= product.CurrentPrice)
                    return (false, $"Giá phải lớn hơn {product.CurrentPrice:N0} VNĐ!", null);

                if (product.HighestBidder == username)
                    return (false, "Bạn đang là người giữ giá cao nhất!", null);

                // Cập nhật giá mới
                product.CurrentPrice = price;
                product.HighestBidder = username;
                product.BidCount++;

                OnLog?.Invoke($"💰 [{username}] đặt giá {price:N0} VNĐ cho [{product.Name}]");

                return (true, "Đặt giá thành công!", product);
            }
        }

        // TRUY VẤN
        // Lấy danh sách sản phẩm (snapshot thread-safe)
        public List<Product> GetProducts()
        {
            lock (_lock)
            {
                return JsonSerializer.Deserialize<List<Product>>(
                    JsonSerializer.Serialize(_products)
                ) ?? new List<Product>();
            }
        }

        // Lấy danh sách sản phẩm dưới dạng JSON string
        public string GetProductsJson()
        {
            lock (_lock)
            {
                return JsonSerializer.Serialize(_products, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
            }
        }

        // Kiểm tra còn sản phẩm Pending không
        public bool HasPendingProducts()
        {
            lock (_lock)
            {
                return _products.Any(p => p.IsPending);
            }
        }

        // Đếm sản phẩm theo trạng thái
        public (int Pending, int Active, int Ended, int Total) GetCounts()
        {
            lock (_lock)
            {
                return (
                    _products.Count(p => p.IsPending),
                    _products.Count(p => p.IsActive),
                    _products.Count(p => p.IsEnded),
                    _products.Count
                );
            }
        }

        // TIMER ĐẾM NGƯỢC
        // Bắt đầu timer (chỉ tick khi có sản phẩm Active)
        private void StartTimer()
        {
            if (_timerRunning) return;
            _timerRunning = true;
            _timer = new System.Threading.Timer(TimerTick, null, 0, 1000);
        }

        // Dừng timer
        public void StopTimer()
        {
            _timerRunning = false;
            _timer?.Dispose();
            _timer = null;
        }

        // Callback mỗi giây: chỉ đếm ngược sản phẩm đang Active
        private void TimerTick(object? state)
        {
            Product? endedProduct = null;
            string winner = "";

            lock (_lock)
            {
                // Guard: thoát sớm nếu timer đã dừng (tránh callback chạy 2 lần)
                if (!_timerRunning) return;

                var active = _products.FirstOrDefault(p => p.IsActive);
                if (active == null)
                {
                    // Không có sản phẩm active → dừng timer
                    _timerRunning = false;
                    _timer?.Dispose();
                    _timer = null;
                    return;
                }

                active.RemainingSeconds--;

                if (active.RemainingSeconds <= 0)
                {
                    // Hết giờ → chuyển sang Ended
                    active.Status = (int)ProductStatus.Ended;
                    active.RemainingSeconds = 0;

                    winner = active.HighestBidder == "Chưa có"
                        ? "Không có người thắng"
                        : active.HighestBidder;

                    endedProduct = active;

                    // Dừng timer (sẽ restart khi admin bấm đấu giá tiếp theo)
                    _timerRunning = false;
                    _timer?.Dispose();
                    _timer = null;
                }
            }

            // Thông báo kết thúc (ngoài lock để tránh deadlock)
            if (endedProduct != null)
            {
                OnLog?.Invoke($"🏆 [{endedProduct.Name}] đã kết thúc! Người thắng: {winner} - Giá: {endedProduct.CurrentPrice:N0} VNĐ");
                OnAuctionEnded?.Invoke(endedProduct, winner);

                // Kiểm tra còn sản phẩm chờ không
                if (!HasPendingProducts())
                {
                    OnLog?.Invoke("🎉 TẤT CẢ sản phẩm đã hoàn tất đấu giá!");
                    OnAllAuctionsCompleted?.Invoke();
                }
            }

            // Broadcast cập nhật sản phẩm
            OnProductsUpdated?.Invoke(GetProducts());
        }
    }
}
