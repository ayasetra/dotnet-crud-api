namespace dotnet_crud_api.Models.DTOs
{
    public class ProdukReadDto
    {
        public int Id { get; set; }
        public required string Nama { get; set; }
        public decimal Harga { get; set; }
        public required string KategoriNama { get; set; }
    }
}