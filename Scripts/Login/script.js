document.addEventListener('DOMContentLoaded', function () {
    const toggleButtons = document.querySelectorAll('.form-toggle-btn');
    const forms = document.querySelectorAll('.auth-form');
    const goToRegister = document.getElementById('go-to-register');
    const goToLogin = document.getElementById('go-to-login');

    // Función para cambiar entre formularios
    function showForm(formId) {
        forms.forEach(form => {
            form.classList.remove('active');
        });
        document.getElementById(formId).classList.add('active');

        toggleButtons.forEach(btn => {
            btn.classList.remove('active');
            if (btn.dataset.form === formId) {
                btn.classList.add('active');
            }
        });
    }

    // Event listeners para los botones de toggle
    toggleButtons.forEach(button => {
        button.addEventListener('click', function () {
            showForm(this.dataset.form);
        });
    });

    // Event listeners para los enlaces de cambio de formulario
    goToRegister.addEventListener('click', function (e) {
        e.preventDefault();
        showForm('register-form');
    });

    goToLogin.addEventListener('click', function (e) {
        e.preventDefault();
        showForm('login-form');
    });

    // Validación de formularios
    document.getElementById('login-form').addEventListener('submit', function (e) {
        e.preventDefault();
        // Aquí iría la lógica de autenticación
        alert('Inicio de sesión exitoso (simulado)');
    });

    document.getElementById('register-form').addEventListener('submit', function (e) {
        e.preventDefault();
        const password = document.getElementById('register-password').value;
        const confirm = document.getElementById('register-confirm').value;

        if (password !== confirm) {
            alert('Las contraseñas no coinciden');
            return;
        }

        // Aquí iría la lógica de registro
        alert('Registro exitoso (simulado)');
    });
});