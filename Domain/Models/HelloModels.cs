using System.ComponentModel.DataAnnotations;

namespace Domain.Models {
    public class GetAppInfoRequest {
        /// <summary>
        /// A Password with MMddmm
        /// </summary>
        [Required(ErrorMessage = "Token not found")]
        public string Token { get; set; }
    }

    public class GetDbBySpAsyncRequest {
        /// <summary>
        /// A Password with MMddmm
        /// </summary>
        [Required(ErrorMessage = "Id not found")]
        public int? Id { get; set; }

    }
}
