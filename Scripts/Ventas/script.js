
const products = [];
let cart = [];
let cartTotal = 0;

$(document).ready(function () {
    
}

document.addEventListener('DOMContentLoaded', function () {
    loadProducts();
    setupEventListeners();
    updateCartDisplay();
});

function loadProducts(filter = 'all') {
    const container = document.getElementById('products-container');
    let filteredProducts = products;

    if (filter !== 'all') {
        filteredProducts = products.filter(product => {
            switch(filter) {
                case 'featured':
                    return product.featured;
                case 'sale':
                    return product.badge === 'sale';
                case 'new':
                    return product.badge === 'new';
                default:
                    return product.category === filter;
            }
        });
    }

    container.innerHTML = filteredProducts.map(product => `
        <div class="product-card animate-in" data-category="${product.category}">
            <div class="product-image">
                ${product.image}
                ${product.badge ? `<div class="product-badge ${product.badge}">${product.badge === 'sale' ? 'Oferta' : 'Nuevo'}</div>` : ''}
            </div>
            <div class="product-info">
                <div class="product-category">${getCategoryName(product.category)}</div>
                <h3 class="product-name">${product.name}</h3>
                <p class="product-description">${product.description}</p>
                <div class="product-price">
                    <div>
                        <span class="price-current">$${product.price}</span>
                        ${product.originalPrice ? `<span class="price-original">$${product.originalPrice}</span>` : ''}
                    </div>
                </div>
                <div class="product-actions">
                    <button class="btn-cart" onclick="addToCart(${product.id})">
                        <i class="fas fa-cart-plus"></i>
                        Agregar
                    </button>
                    <button class="btn-favorite" onclick="toggleFavorite(this)">
                        <i class="fas fa-heart"></i>
                    </button>
                </div>
            </div>
        </div>
    `).join('');
}

// Get category display name
function getCategoryName(category) {
    const names = {
        'electronics': 'Electrónicos',
        'clothing': 'Ropa',
        'home': 'Hogar',
        'sports': 'Deportes',
        'books': 'Libros'
    };
    return names[category] || category;
}

// Setup event listeners
function setupEventListeners() {
    // Category navigation
    document.querySelectorAll('.nav-category').forEach(link => {
        link.addEventListener('click', function(e) {
            e.preventDefault();
                    
            // Update active category
            document.querySelectorAll('.nav-category').forEach(l => l.classList.remove('active'));
            this.classList.add('active');
                    
            // Load filtered products
            const category = this.dataset.category;
            loadProducts(category);
        });
    });

    // Category cards
    document.querySelectorAll('.category-card').forEach(card => {
        card.addEventListener('click', function() {
            const category = this.dataset.category;
                    
            // Update navigation
            document.querySelectorAll('.nav-category').forEach(l => l.classList.remove('active'));
            document.querySelector(`[data-category="${category}"]`).classList.add('active');
                    
            // Load products and scroll
            loadProducts(category);
            document.getElementById('products').scrollIntoView({ behavior: 'smooth' });
        });
    });

    // Filter buttons
    document.querySelectorAll('.filter-btn').forEach(btn => {
        btn.addEventListener('click', function() {
            // Update active filter
            document.querySelectorAll('.filter-btn').forEach(b => b.classList.remove('active'));
            this.classList.add('active');
                    
            // Load filtered products
            const filter = this.dataset.filter;
            loadProducts(filter);
        });
    });

    // Search functionality
    const searchInput = document.querySelector('.search-input');
    searchInput.addEventListener('input', function() {
        const searchTerm = this.value.toLowerCase();
        searchProducts(searchTerm);
    });

    // Smooth scrolling for hero button
    document.querySelector('.hero-btn').addEventListener('click', function(e) {
        e.preventDefault();
        document.getElementById('products').scrollIntoView({ behavior: 'smooth' });
    });
}

// Search products
function searchProducts(searchTerm) {
    if (searchTerm === '') {
        loadProducts();
        return;
    }

    const filteredProducts = products.filter(product => 
        product.name.toLowerCase().includes(searchTerm) ||
        product.description.toLowerCase().includes(searchTerm) ||
        getCategoryName(product.category).toLowerCase().includes(searchTerm)
    );

    const container = document.getElementById('products-container');
    if (filteredProducts.length === 0) {
        container.innerHTML = `
            <div style="grid-column: 1 / -1; text-align: center; padding: 3rem;">
                <i class="fas fa-search" style="font-size: 3rem; color: var(--gray); margin-bottom: 1rem;"></i>
                <h3>No se encontraron productos</h3>
                <p style="color: var(--gray);">Intenta con otros términos de búsqueda</p>
            </div>
        `;
    } else {
        container.innerHTML = filteredProducts.map(product => `
            <div class="product-card animate-in" data-category="${product.category}">
                <div class="product-image">
                    ${product.image}
                    ${product.badge ? `<div class="product-badge ${product.badge}">${product.badge === 'sale' ? 'Oferta' : 'Nuevo'}</div>` : ''}
                </div>
                <div class="product-info">
                    <div class="product-category">${getCategoryName(product.category)}</div>
                    <h3 class="product-name">${product.name}</h3>
                    <p class="product-description">${product.description}</p>
                    <div class="product-price">
                        <div>
                            <span class="price-current">${product.price}</span>
                            ${product.originalPrice ? `<span class="price-original">${product.originalPrice}</span>` : ''}
                        </div>
                    </div>
                    <div class="product-actions">
                        <button class="btn-cart" onclick="addToCart(${product.id})">
                            <i class="fas fa-cart-plus"></i>
                            Agregar
                        </button>
                        <button class="btn-favorite" onclick="toggleFavorite(this)">
                            <i class="fas fa-heart"></i>
                        </button>
                    </div>
                </div>
            </div>
        `).join('');
    }
}

// Add product to cart
function addToCart(productId) {
    const product = products.find(p => p.id === productId);
    const existingItem = cart.find(item => item.id === productId);

    if (existingItem) {
        existingItem.quantity += 1;
    } else {
        cart.push({
            id: product.id,
            name: product.name,
            price: product.price,
            image: product.image,
            quantity: 1
        });
    }

    updateCartDisplay();
    showCartNotification(product.name);
}

// Remove product from cart
function removeFromCart(productId) {
    cart = cart.filter(item => item.id !== productId);
    updateCartDisplay();
}

// Update quantity in cart
function updateQuantity(productId, change) {
    const item = cart.find(item => item.id === productId);
    if (item) {
        item.quantity += change;
        if (item.quantity <= 0) {
            removeFromCart(productId);
        } else {
            updateCartDisplay();
        }
    }
}

// Update cart display
function updateCartDisplay() {
    const cartCount = document.getElementById('cart-count');
    const cartItems = document.getElementById('cart-items');
    const cartTotal = document.getElementById('cart-total');

    // Update cart count
    const totalItems = cart.reduce((sum, item) => sum + item.quantity, 0);
    cartCount.textContent = totalItems;

    // Update cart items
    if (cart.length === 0) {
        cartItems.innerHTML = `
            <div style="text-align: center; padding: 3rem 1rem; color: var(--gray);">
                <i class="fas fa-shopping-cart" style="font-size: 3rem; margin-bottom: 1rem;"></i>
                <p>Tu carrito está vacío</p>
                <p style="font-size: 0.9rem;">Agrega algunos productos para comenzar</p>
            </div>
        `;
    } else {
        cartItems.innerHTML = cart.map(item => `
            <div class="cart-item">
                <div class="cart-item-image">
                    ${item.image}
                </div>
                <div class="cart-item-info">
                    <div class="cart-item-name">${item.name}</div>
                    <div class="cart-item-price">${(item.price * item.quantity).toFixed(2)}</div>
                    <div class="quantity-controls">
                        <button class="quantity-btn" onclick="updateQuantity(${item.id}, -1)">
                            <i class="fas fa-minus"></i>
                        </button>
                        <span style="padding: 0 0.5rem; font-weight: 600;">${item.quantity}</span>
                        <button class="quantity-btn" onclick="updateQuantity(${item.id}, 1)">
                            <i class="fas fa-plus"></i>
                        </button>
                        <button class="quantity-btn" onclick="removeFromCart(${item.id})" style="margin-left: 0.5rem; color: var(--danger);">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                </div>
            </div>
        `).join('');
    }

    // Update total
    const total = cart.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    cartTotal.textContent = `${total.toFixed(2)}`;
}

// Toggle cart sidebar
function toggleCart() {
    const sidebar = document.getElementById('cart-sidebar');
    const overlay = document.querySelector('.cart-overlay');
            
    sidebar.classList.toggle('open');
    overlay.classList.toggle('show');
}

// Toggle favorite
function toggleFavorite(button) {
    button.classList.toggle('active');
            
    if (button.classList.contains('active')) {
        button.style.transform = 'scale(1.2)';
        setTimeout(() => {
            button.style.transform = 'scale(1)';
        }, 200);
    }
}

// Show cart notification
function showCartNotification(productName) {
    // Create notification element
    const notification = document.createElement('div');
    notification.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        background: var(--success);
        color: white;
        padding: 1rem 1.5rem;
        border-radius: 8px;
        box-shadow: var(--shadow-md);
        z-index: 1001;
        transform: translateX(400px);
        transition: var(--transition);
    `;
    notification.innerHTML = `
        <i class="fas fa-check-circle" style="margin-right: 0.5rem;"></i>
        ${productName} agregado al carrito
    `;

    document.body.appendChild(notification);

    // Show notification
    setTimeout(() => {
        notification.style.transform = 'translateX(0)';
    }, 100);

    // Hide notification
    setTimeout(() => {
        notification.style.transform = 'translateX(400px)';
        setTimeout(() => {
            document.body.removeChild(notification);
        }, 300);
    }, 3000);
}

// Checkout process
function checkout() {
    if (cart.length === 0) {
        alert('Tu carrito está vacío');
        return;
    }

    const total = cart.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    const itemCount = cart.reduce((sum, item) => sum + item.quantity, 0);

    if (confirm(`¿Proceder al pago?\n\nTotal: ${total.toFixed(2)}\nProductos: ${itemCount} artículos`)) {
        // Simulate checkout process
        alert('¡Compra realizada con éxito!\n\nGracias por tu compra. Recibirás un email de confirmación.');
                
        // Clear cart
        cart = [];
        updateCartDisplay();
        toggleCart();
    }
}

// Intersection Observer for animations
const observerOptions = {
    threshold: 0.1,
    rootMargin: '0px 0px -50px 0px'
};

const observer = new IntersectionObserver((entries) => {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            entry.target.classList.add('animate-in');
            observer.unobserve(entry.target);
        }
    });
}, observerOptions);

// Observe elements for animation
document.addEventListener('DOMContentLoaded', function() {
    setTimeout(() => {
        document.querySelectorAll('.product-card, .category-card').forEach(el => {
            observer.observe(el);
        });
    }, 100);
});

// Close cart when clicking outside
document.addEventListener('click', function(e) {
    const sidebar = document.getElementById('cart-sidebar');
    const cartBtn = document.querySelector('[onclick="toggleCart()"]');
            
    if (sidebar.classList.contains('open') && 
        !sidebar.contains(e.target) && 
        !cartBtn.contains(e.target)) {
        toggleCart();
    }
});

// Keyboard navigation
document.addEventListener('keydown', function(e) {
    if (e.key === 'Escape') {
        const sidebar = document.getElementById('cart-sidebar');
        if (sidebar.classList.contains('open')) {
            toggleCart();
        }
    }
});

// Price formatting
function formatPrice(price) {
    return new Intl.NumberFormat('es-MX', {
        style: 'currency',
        currency: 'MXN'
    }).format(price);
}

// Load more products (infinite scroll simulation)
let isLoading = false;
        
window.addEventListener('scroll', function() {
    if (isLoading) return;
            
    const scrollTop = window.pageYOffset || document.documentElement.scrollTop;
    const windowHeight = window.innerHeight;
    const docHeight = document.documentElement.offsetHeight;
            
    if (scrollTop + windowHeight >= docHeight - 200) {
        // Simulate loading more products
        console.log('Load more products...');
    }
});


function getProductos() {
    block();

    $.ajax({
        url: "HomePage.aspx/ObtenerProductos"
    })
}