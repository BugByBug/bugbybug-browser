public async Task<Order> GetOrder(Guid orderId)
        {
            var order = await _dbContext.Orders.FindAsync(orderId);
            if (order == null)
            {
                throw new OrderNotFoundException(orderId);
            }

            var transaction = _dbContext.Transactions
                .FirstOrDefault(t => t.OrderId == orderId);

            if (transaction == null)
            {
                transaction = new Transaction
                {
                    Id = Guid.NewGuid(),
                    Status = "Pending",
                    TransactionDate = DateTime.Now
                };
            }

            return new Order
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                ProductId = order.ProductId,
                Quantity = order.Quantity,
                TotalAmount = order.TotalAmount,
                TransactionId = transaction.Id,
                TransactionStatus = transaction.Status,
                TransactionDate = transaction.TransactionDate
            };
        }