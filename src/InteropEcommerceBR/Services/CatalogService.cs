using InteropEcommerceBR.Models;

namespace InteropEcommerceBR.Services;

public sealed class CatalogService
{
    private const string DefaultCurrency = "BRL";

    private static readonly IReadOnlyList<Product> Products =
    [
        new(1, "Notebook Titan X", 6299.90m, DefaultCurrency, "Informática", true),
        new(2, "Smartphone Aurora 5G", 2499.00m, DefaultCurrency, "Telefonia", true),
        new(3, "Fone Bluetooth Pulse", 399.99m, DefaultCurrency, "Áudio", false),
        new(4, "Smart TV 55\" Vision", 3199.50m, DefaultCurrency, "TV e Vídeo", true),
        new(5, "Teclado Mecânico Orion", 529.90m, DefaultCurrency, "Periféricos", true),
        new(6, "Mouse Gamer Falcon", 249.90m, DefaultCurrency, "Periféricos", true),
        new(7, "Monitor 27\" QHD Iris", 1899.00m, DefaultCurrency, "Informática", true),
        new(8, "Webcam Full HD Stream", 329.00m, DefaultCurrency, "Periféricos", false),
        new(9, "SSD NVMe 1TB Velocity", 699.90m, DefaultCurrency, "Armazenamento", true),
        new(10, "HD Externo 2TB Atlas", 499.90m, DefaultCurrency, "Armazenamento", true),
        new(11, "Roteador Wi-Fi 6 Nimbus", 579.90m, DefaultCurrency, "Redes", true),
        new(12, "Switch 8 Portas ProNet", 219.90m, DefaultCurrency, "Redes", true),
        new(13, "Cadeira Ergonômica Atlas", 1299.00m, DefaultCurrency, "Escritório", false),
        new(14, "Mesa Digital Elevável UpDesk", 2199.90m, DefaultCurrency, "Escritório", true),
        new(15, "Impressora Laser MonoJet", 1149.90m, DefaultCurrency, "Impressão", true),
        new(16, "Multifuncional InkFlow", 849.90m, DefaultCurrency, "Impressão", false),
        new(17, "Tablet NeoTab 11", 1899.90m, DefaultCurrency, "Tablets", true),
        new(18, "Caneta Stylus NeoPen", 219.00m, DefaultCurrency, "Tablets", true),
        new(19, "Smartwatch Pulse Fit", 799.90m, DefaultCurrency, "Wearables", true),
        new(20, "Pulseira Smart Move", 299.90m, DefaultCurrency, "Wearables", true),
        new(21, "Caixa de Som Boom Mini", 349.90m, DefaultCurrency, "Áudio", true),
        new(22, "Soundbar CineMax", 1399.00m, DefaultCurrency, "Áudio", false),
        new(23, "Headset Pro Voice", 459.90m, DefaultCurrency, "Áudio", true),
        new(24, "Microfone Condensador Studio One", 629.90m, DefaultCurrency, "Áudio", true),
        new(25, "Câmera de Segurança Home Cam", 389.90m, DefaultCurrency, "Casa Inteligente", true),
        new(26, "Fechadura Smart Lock S2", 999.90m, DefaultCurrency, "Casa Inteligente", false),
        new(27, "Lâmpada Wi-Fi Color", 89.90m, DefaultCurrency, "Casa Inteligente", true),
        new(28, "Tomada Inteligente PlugMax", 79.90m, DefaultCurrency, "Casa Inteligente", true),
        new(29, "Console Gamer Nova", 4499.90m, DefaultCurrency, "Games", true),
        new(30, "Controle Sem Fio Nova Pad", 349.90m, DefaultCurrency, "Games", true),
        new(31, "Jogo Corrida Turbo X", 299.90m, DefaultCurrency, "Games", false),
        new(32, "Jogo Aventura Horizon BR", 279.90m, DefaultCurrency, "Games", true),
        new(33, "Notebook LiteBook 14", 3499.90m, DefaultCurrency, "Informática", true),
        new(34, "Notebook Creator Pro 16", 8799.90m, DefaultCurrency, "Informática", true),
        new(35, "Memória RAM 16GB Hyper", 389.90m, DefaultCurrency, "Componentes", true),
        new(36, "Placa de Vídeo Vortex 12GB", 3999.90m, DefaultCurrency, "Componentes", false),
        new(37, "Processador OctaCore Z8", 2299.90m, DefaultCurrency, "Componentes", true),
        new(38, "Cooler AirFlow Max", 249.90m, DefaultCurrency, "Componentes", true),
        new(39, "Fonte 750W Gold", 699.90m, DefaultCurrency, "Componentes", true),
        new(40, "Placa-Mãe Prime X", 1399.90m, DefaultCurrency, "Componentes", true),
        new(41, "Smartphone Vega Pro", 3299.90m, DefaultCurrency, "Telefonia", true),
        new(42, "Smartphone Vega Lite", 1699.90m, DefaultCurrency, "Telefonia", true),
        new(43, "Carregador Turbo 65W", 149.90m, DefaultCurrency, "Telefonia", true),
        new(44, "Cabo USB-C Ultra", 49.90m, DefaultCurrency, "Telefonia", true),
        new(45, "Película Premium Shield", 39.90m, DefaultCurrency, "Telefonia", false),
        new(46, "Tripé Compact Vision", 129.90m, DefaultCurrency, "Foto e Vídeo", true),
        new(47, "Câmera Mirrorless M50", 5299.90m, DefaultCurrency, "Foto e Vídeo", true),
        new(48, "Lente 50mm Prime", 1799.90m, DefaultCurrency, "Foto e Vídeo", false),
        new(49, "Drone AirShot 4K", 6899.90m, DefaultCurrency, "Foto e Vídeo", true),
        new(50, "Cartão SD 256GB Pro", 289.90m, DefaultCurrency, "Armazenamento", true),
        new(51, "Projetor Full HD Bright", 2499.90m, DefaultCurrency, "TV e Vídeo", true),
        new(52, "Suporte Articulado TV", 199.90m, DefaultCurrency, "TV e Vídeo", true),
        new(53, "TV 65\" Quantum HDR", 4899.90m, DefaultCurrency, "TV e Vídeo", false),
        new(54, "Mini PC Office Cube", 2999.90m, DefaultCurrency, "Informática", true),
        new(55, "All-in-One Studio 24", 5599.90m, DefaultCurrency, "Informática", true),
        new(56, "Scanner de Mesa ScanFast", 999.90m, DefaultCurrency, "Impressão", true),
        new(57, "No-Break 1200VA Safe", 1299.90m, DefaultCurrency, "Energia", true),
        new(58, "Filtro de Linha 8 Tomadas", 89.90m, DefaultCurrency, "Energia", true),
        new(59, "Hub USB-C 7 em 1", 269.90m, DefaultCurrency, "Periféricos", true),
        new(60, "Docking Station Dual", 899.90m, DefaultCurrency, "Periféricos", false),
        new(61, "Leitor Biométrico Access", 319.90m, DefaultCurrency, "Segurança", true),
        new(62, "Token USB CriptoKey", 219.90m, DefaultCurrency, "Segurança", true),
        new(63, "Kit Teclado + Mouse Office", 199.90m, DefaultCurrency, "Periféricos", true),
        new(64, "Mousepad XL Speed", 89.90m, DefaultCurrency, "Periféricos", true),
        new(65, "Ventilador de Mesa SmartCool", 259.90m, DefaultCurrency, "Casa", true),
        new(66, "Purificador de Ar PureHome", 1199.90m, DefaultCurrency, "Casa", false),
        new(67, "Aspirador Robô CleanBot", 2399.90m, DefaultCurrency, "Casa", true),
        new(68, "Cafeteira Programável Brew+", 499.90m, DefaultCurrency, "Casa", true),
        new(69, "Kindle Reader Lumi", 699.90m, DefaultCurrency, "Leitura", true),
        new(70, "Luminária LED Desk Pro", 159.90m, DefaultCurrency, "Escritório", true),
        new(71, "Gravador de Voz Pocket", 219.90m, DefaultCurrency, "Áudio", true),
        new(72, "Adaptador Bluetooth 5.3", 99.90m, DefaultCurrency, "Conectividade", true),
        new(73, "Repetidor Wi-Fi Mesh Node", 349.90m, DefaultCurrency, "Redes", true),
        new(74, "Servidor NAS 4 Baias", 4299.90m, DefaultCurrency, "Armazenamento", false),
        new(75, "Mochila Tech Antifurto", 299.90m, DefaultCurrency, "Acessórios", true),
        new(76, "Suporte para Notebook Flex", 149.90m, DefaultCurrency, "Acessórios", true),
        new(77, "Power Bank 20000mAh", 249.90m, DefaultCurrency, "Telefonia", true),
        new(78, "Carregador Veicular USB-C", 89.90m, DefaultCurrency, "Telefonia", true),
        new(79, "Headphone ANC Silence", 999.90m, DefaultCurrency, "Áudio", true),
        new(80, "Ring Light Creator 12\"", 189.90m, DefaultCurrency, "Foto e Vídeo", true)
    ];

    public IEnumerable<Product> GetFeaturedProducts() => Products.Take(3);

    public InventorySummary GetInventorySummary()
    {
        int total = Products.Count;
        int inStock = Products.Count(p => p.InStock);
        var outOfStock = total - inStock;

        return new InventorySummary(total, inStock, outOfStock, DateTimeOffset.UtcNow);
    }

    public PricingSummary GetPricingSummary()
    {
        decimal min = Products.Min(p => p.Price);
        decimal max = Products.Max(p => p.Price);
        decimal average = Math.Round(Products.Average(p => p.Price), 2);

        return new PricingSummary(DefaultCurrency, min, max, average, DateTimeOffset.UtcNow);
    }
}

public sealed record InventorySummary(int Total, int InStock, int OutOfStock, DateTimeOffset UpdatedAt);

public sealed record PricingSummary(string Currency, decimal Min, decimal Max, decimal Average, DateTimeOffset UpdatedAt);
