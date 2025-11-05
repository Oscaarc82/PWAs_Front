<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HomePage.aspx.cs" Inherits="Vista_Ventas_HomePage" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>PWA's | E-commerce Premium</title>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css">
    <link rel="stylesheet" href="../../Styles/Ventas/css.css"/>
</head>
<body>
    <!-- Header -->
    <header class="header">
        <div class="header-content">
            <div class="logo">
                <i class="fas fa-shopping-bag"></i>
                PWA's
            </div>

            <div class="search-bar">
                <i class="fas fa-search search-icon"></i>
                <input type="text" class="search-input" placeholder="Buscar productos...">
            </div>

            <div class="header-actions">
                <button class="header-btn" title="Lista de deseos">
                    <i class="fas fa-heart"></i>
                </button>
                <button class="header-btn" onclick="toggleCart()" title="Carrito de compras">
                    <i class="fas fa-shopping-cart"></i>
                    <span class="cart-badge" id="cart-count">0</span>
                </button>
                <a href="../../Login.aspx" class="header-btn" title="Mi cuenta" id="btnLogin">
                    <i class="fas fa-user icons"></i>
                </a>
            </div>
        </div>
    </header>

    <!-- Navigation -->
    <nav class="nav-bar">
        <div class="nav-content">
            <div class="nav-categories">
                <a href="#" class="nav-category active" data-category="all">Todos</a>
                <a href="#" class="nav-category" data-category="electronics">Electrónicos</a>
                <a href="#" class="nav-category" data-category="clothing">Ropa</a>
                <a href="#" class="nav-category" data-category="home">Hogar</a>
                <a href="#" class="nav-category" data-category="sports">Deportes</a>
                <a href="#" class="nav-category" data-category="books">Libros</a>
            </div>
        </div>
    </nav>

    <!-- Hero Section -->
    <section class="hero-section">
        <div class="hero-content">
            <h1 class="hero-title">¡Ofertas Increíbles!</h1>
            <p class="hero-subtitle">Descubre los mejores productos con descuentos de hasta el 50%</p>
            <a href="#products" class="hero-btn">
                <i class="fas fa-arrow-down"></i>
                Ver Productos
            </a>
        </div>
    </section>

    <!-- Main Container -->
    <main class="main-container">
        <!-- Categories Section -->
        <section class="categories-section">
            <h2 class="section-title">Categorías Populares</h2>
            <div class="categories-grid">
                <div class="category-card animate-in" data-category="electronics">
                    <div class="category-icon">
                        <i class="fas fa-laptop"></i>
                    </div>
                    <div class="category-name">Electrónicos</div>
                    <div class="category-count">156 productos</div>
                </div>

                <div class="category-card animate-in animate-delay-1" data-category="clothing">
                    <div class="category-icon">
                        <i class="fas fa-tshirt"></i>
                    </div>
                    <div class="category-name">Ropa</div>
                    <div class="category-count">243 productos</div>
                </div>

                <div class="category-card animate-in animate-delay-2" data-category="home">
                    <div class="category-icon">
                        <i class="fas fa-home"></i>
                    </div>
                    <div class="category-name">Hogar</div>
                    <div class="category-count">87 productos</div>
                </div>

                <div class="category-card animate-in animate-delay-3" data-category="sports">
                    <div class="category-icon">
                        <i class="fas fa-dumbbell"></i>
                    </div>
                    <div class="category-name">Deportes</div>
                    <div class="category-count">124 productos</div>
                </div>
            </div>
        </section>

        <!-- Products Section -->
        <section class="products-section" id="products">
            <div class="products-header">
                <h2 class="section-title">Productos Destacados</h2>
                <div class="filter-buttons">
                    <button class="filter-btn active" data-filter="all">Todos</button>
                    <button class="filter-btn" data-filter="featured">Destacados</button>
                    <button class="filter-btn" data-filter="sale">En Oferta</button>
                    <button class="filter-btn" data-filter="new">Nuevos</button>
                </div>
            </div>

            <div class="products-grid" id="products-container">
                <!-- Products will be loaded here by JavaScript -->
            </div>
        </section>
    </main>

    <!-- Cart Sidebar -->
    <div class="cart-overlay" onclick="toggleCart()"></div>
    <div class="cart-sidebar" id="cart-sidebar">
        <div class="cart-header">
            <h3 class="cart-title">Carrito de Compras</h3>
            <button class="cart-close" onclick="toggleCart()">
                <i class="fas fa-times"></i>
            </button>
        </div>

        <div class="cart-items" id="cart-items">
            <!-- Cart items will be loaded here -->
        </div>

        <div class="cart-footer">
            <div class="cart-total">
                <span>Total:</span>
                <span id="cart-total">$0.00</span>
            </div>
            <button class="checkout-btn" onclick="checkout()">
                <i class="fas fa-credit-card"></i>
                Proceder al Pago
            </button>
        </div>
    </div>
    <script src="../../Scripts/Ventas/script.js"></script>
</body>
</html>
