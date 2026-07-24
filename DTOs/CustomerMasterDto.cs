namespace ERP.API.DTOs
{
    public class CustomerMasterDto
    {
        public int CATEID { get; set; }
        public string CATENAME { get; set; }
        public string CATEDNAME { get; set; }
        public string? CATEADDR1 { get; set; }
        public string? CATEADDR2 { get; set; }
        public string? CATEADDR3 { get; set; }
        public string CATEADDR4 { get; set; }
        public string? CATEADDR5 { get; set; }
        public int LOCTID { get; set; }
        public string? LocationName { get; set; }
        public int STATEID { get; set; }
        public string? StateName { get; set; }
        public string? CATEPHN1 { get; set; }
        public string? CATEPHN2 { get; set; }
        public string? CATEPHN3 { get; set; }
        public string? CATEPHN4 { get; set; }
        public string? CATEPNAME { get; set; }
        public string? CATEMAIL { get; set; }
        public string? CATE_GST_NO { get; set; }
        public string? CATE_PAN_NO { get; set; }
        public string? CATE_TAN_NO { get; set; }
        public string? CATE_PEST_LIC_NO { get; set; }
        public string? CATE_SEED_LIC_NO { get; set; }
        public string CATECODE { get; set; }
        public int CATE_CRDTPRD { get; set; }
        public string? CATE_BANK_NAME { get; set; }
        public string? CATE_BRNCH_NAME { get; set; }
        public string? CATE_IFSC_CODE { get; set; }
        public string? CATE_ACNO { get; set; }
        public string? CATE_IBAN_CODE { get; set; }
        public string? CATE_SWIFT_CODE { get; set; }
        public string? CATE_DSGNDESC { get; set; }
        public short DISPSTATUS { get; set; }
    }
}