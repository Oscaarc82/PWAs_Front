<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html>
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no">
    <title></title>
    <!--Scripts-->

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />

        <!---****************** INICIO CSS **********************--->
    <script src="Scripts/Sistema/jquery-1.10.2.js"></script>
    <script src="Scripts/Sistema/bootstrapValidator.js"></script>
    <script src="Scripts/Sistema/jsblockUI.js"></script>
    <script src="Scripts/Sistema/jsNotificaciones.js"></script>
    <script src="Styles/Sistema/Bootsrap/js/bootstrap.min.js"></script>
    <script src="Scripts/Sistema/jquery.dataTables.min.js"></script>
    <script src="Scripts/Sistema/notify-master/bootstrap-notify.min.js"></script>
    <script src="Scripts/Sistema/js_general.js?v=4"></script>
    <script src="Scripts/Sistema/bootstrap-select.js"></script>
    <script src="Scripts/Sistema/bootstrap-datepicker.js"></script>
    <!---****************** FIN CSS **********************--->

    <!---****************** INICIO JQUERY **********************--->

    <!---****************** FIN JQUERY **********************--->

    <link href="Styles/Login/style.css" rel="stylesheet" />
</head>
<body>
    <div class="auth-container">
        <div class="auth-welcome">
            <i class="fas fa-lock auth-welcome-icon"></i>
            <h2>Bienvenido a nuestro sistema</h2>
            <p>Accede a tu cuenta o regístrate para disfrutar de todos nuestros servicios exclusivos.</p>
        </div>
        
        <div class="auth-forms">
            <div class="form-toggle">
                <button class="form-toggle-btn active" data-form="login-form">Iniciar Sesión</button>
                <button class="form-toggle-btn" data-form="register-form">Registrarse</button>
            </div>
            
            <form class="auth-form active" id="login-form">
                <h3>Ingresa a tu cuenta</h3>
                
                <div class="input-group">
                    <label for="login-email">Correo electrónico</label>
                    <input type="email" id="login-email" placeholder="tu@email.com" required>
                    <i class="fas fa-envelope input-icon"></i>
                </div>
                
                <div class="input-group">
                    <label for="login-password">Contraseña</label>
                    <input type="password" id="login-password" placeholder="Ingresa tu contraseña" required>
                    <i class="fas fa-lock input-icon"></i>
                </div>
                
                <button type="submit">Acceder</button>
                
                <div class="additional-links">
                    <a href="#">¿Olvidaste tu contraseña?</a>
                </div>
                
                <div class="divider"><span>o continúa con</span></div>
                
                <div class="social-login">
                    <div class="social-btn google">
                        <i class="fab fa-google"></i>
                    </div>
                    <div class="social-btn facebook">
                        <i class="fab fa-facebook-f"></i>
                    </div>
                    <div class="social-btn twitter">
                        <i class="fab fa-twitter"></i>
                    </div>
                </div>
                
                <div class="additional-links">
                    ¿No tienes una cuenta? <a href="#" id="go-to-register">Regístrate ahora</a>
                </div>
            </form>
            
            <form class="auth-form" id="register-form">
                <h3>Crear una cuenta</h3>
                
                <div class="input-group">
                    <label for="register-name">Nombre completo</label>
                    <input type="text" id="register-name" placeholder="Tu nombre completo" required>
                    <i class="fas fa-user input-icon"></i>
                </div>
                
                <div class="input-group">
                    <label for="register-email">Correo electrónico</label>
                    <input type="email" id="register-email" placeholder="tu@email.com" required>
                    <i class="fas fa-envelope input-icon"></i>
                </div>
                
                <div class="input-group">
                    <label for="register-password">Contraseña</label>
                    <input type="password" id="register-password" placeholder="Crea una contraseña segura" required>
                    <i class="fas fa-lock input-icon"></i>
                </div>
                
                <div class="input-group">
                    <label for="register-confirm">Confirmar contraseña</label>
                    <input type="password" id="register-confirm" placeholder="Repite tu contraseña" required>
                    <i class="fas fa-lock input-icon"></i>
                </div>
                
                <button type="submit">Registrarse</button>
                
                <div class="additional-links">
                    ¿Ya tienes una cuenta? <a href="#" id="go-to-login">Inicia sesión</a>
                </div>
            </form>
        </div>
    </div>

    <script src="Scripts/Login/script.js" type="text/javascript"></script>
</body>
</html>
