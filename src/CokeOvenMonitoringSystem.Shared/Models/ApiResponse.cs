namespace CokeOvenMonitoringSystem.Shared.Models
{
    /// <summary>
    /// API 通用响应
    /// </summary>
    public class ApiResponse<T>
    {
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 状态码
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// 数据
        /// </summary>
        public T Data { get; set; } = default!;

        /// <summary>
        /// 响应时间
        /// </summary>
        public DateTime ResponseTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 总条数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 页数
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 创建成功响应
        /// </summary>
        public static ApiResponse<T> SuccessResult(T data, string message = "操作成功")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Code = 200,
                Message = message,
                Data = data
            };
        }

        /// <summary>
        /// 创建分页响应
        /// </summary>
        public static ApiResponse<T> SuccessPageResult(T data, int totalCount, int pageSize, int pageIndex, string message = "操作成功")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Code = 200,
                Message = message,
                Data = data,
                TotalCount = totalCount,
                PageSize = pageSize,
                PageIndex = pageIndex
            };
        }

        /// <summary>
        /// 创建失败响应
        /// </summary>
        public static ApiResponse<T> ErrorResult(string message, int code = 500)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Code = code,
                Message = message
            };
        }

        /// <summary>
        /// 创建参数验证失败响应
        /// </summary>
        public static ApiResponse<T> ValidationError(string message)
        {
            return new ApiResponse<T>
            {
                Success = false,
                Code = 400,
                Message = message
            };
        }

        /// <summary>
        /// 创建未授权响应
        /// </summary>
        public static ApiResponse<T> Unauthorized(string message = "未授权")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Code = 401,
                Message = message
            };
        }

        /// <summary>
        /// 创建无权限响应
        /// </summary>
        public static ApiResponse<T> Forbidden(string message = "无权限")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Code = 403,
                Message = message
            };
        }

        /// <summary>
        /// 创建未找到响应
        /// </summary>
        public static ApiResponse<T> NotFound(string message = "未找到资源")
        {
            return new ApiResponse<T>
            {
                Success = false,
                Code = 404,
                Message = message
            };
        }
    }

    /// <summary>
    /// API 响应（无数据）
    /// </summary>
    public class ApiResponse : ApiResponse<object>
    {
        public static ApiResponse SuccessResult(string message = "操作成功")
        {
            return new ApiResponse
            {
                Success = true,
                Code = 200,
                Message = message
            };
        }
    }
}