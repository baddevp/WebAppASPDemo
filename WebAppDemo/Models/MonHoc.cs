using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppDemo.Models
{
    
        [Table("MonHoc")]
        public class MonHoc
        {
            public long Id { get; set; }
            public string TenMonHoc { get; set; }
            public int SoTinChi { get; set; }
            public bool active { get; set; }
    }
}

