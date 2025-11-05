;(function () {
    "use strict";

    function setup($) {
        $.fn._fadeIn = $.fn.fadeIn;

        var noOp = $.noop || function () { };

        // this bit is to ensure we don't call setExpression when we shouldn't (with extra muscle to handle
        // confusing userAgent strings on Vista)
        var msie = /MSIE/.test(navigator.userAgent);
        var ie6 = /MSIE 6.0/.test(navigator.userAgent) && !/MSIE 8.0/.test(navigator.userAgent);
        var mode = document.documentMode || 0;
        var setExpr = $.isFunction(document.createElement('div').style.setExpression);

        ///Función para mandar notificaciones
        $.notificacionMsj=function(tipo,mensaje){
            ///TIPO DE ICONO
            var tipeIcon='',typeAlert='';
            ///SI ES 1 ES EXITO
            if(tipo==1){tipeIcon="icon_green glyphicon glyphicon-ok-sign"; typeAlert='success';}
            ///SI ES 2 ES ALERTA
            else if(tipo==2){tipeIcon="icon_yellow glyphicon glyphicon-alert";typeAlert='warning';}
            ///SI ES 3 ES ERROR
            else if(tipo==3){tipeIcon="icon_red glyphicon glyphicon-remove-sign"; typeAlert='danger';}
            ///SI ES 4 ES ERROR
            else { tipeIcon = "icon_red glyphicon glyphicon-remove-sign"; typeAlert = 'danger'; }

            $.notify({
	            // options
	            message: mensaje,
                icon:tipeIcon
                },
                {
	            // settings
	            type: typeAlert,
                animate: {
                    enter: 'animated fadeInDown',
                    exit: 'animated fadeOutUp'
                },
                placement: {
                            from: "top",
                            align: "right"
                            },
                offset: 20,
                spacing: 10,
                delay: 2000,
                timer: 1000
            });


        }


        /* Función para bloquear la pantalla */

        $.bloquearPantalla = function (msj) {
            // HTML para el mensaje que se mostrará en la pantalla bloqueada
            var mensaje = `
                <div style="display: flex; flex-direction: column; align-items: center; justify-content: center;">
                    <div class="row">
                        <img src="../../Styles/Imagenes/LogotipoNADSICortado.png" style="margin-bottom: .5px; height: 50px;">
                    </div>
                    <div class="spinner-dots" style="margin-bottom: .5px;">
                        <div></div><div></div><div></div><div></div>
                    </div>
                    <div style="margin-top: 10px; font-family: Century Gothic, sans-serif; font-size: 25px; color: #00337F;">
                        ${msj || 'Cargando...'}
                    </div>
                </div>
            `;

            // Configuración y llamada a la función blockUI para bloquear la pantalla
            $.blockUI({
                message: mensaje,
                css: {
                    border: 'none',
                    padding: '15px',
                    backgroundColor: 'rgba(184, 184, 184, .65)',
                    '-webkit-border-radius': '10px',
                    '-moz-border-radius': '10px',
                    borderRadius: '10px',
                    opacity: 1,
                    color: '#fff',
                    'z-index': 55555555
                },
                overlayCSS: {
                    backgroundColor: 'rgba(0, 0, 0, .3)',
                    opacity: .3,
                    cursor: 'wait'
                }
            });

            // Agregar estilos para el spinner
            $('<style>')
                .prop('type', 'text/css')
                .html(`
            .spinner-dots {
                display: inline-block;
                position: relative;
                width: 80px;
                height: 80px;
            }
            .spinner-dots div {
                position: absolute;
                top: 33px;
                width: 13px;
                height: 13px;
                border-radius: 50%;
                background: #00337F;
                animation-timing-function: cubic-bezier(0, 1, 1, 0);
            }
            .spinner-dots div:nth-child(1) {
                left: 8px;
                animation: spinner-dots1 0.6s infinite;
            }
            .spinner-dots div:nth-child(2) {
                left: 8px;
                animation: spinner-dots2 0.6s infinite;
            }
            .spinner-dots div:nth-child(3) {
                left: 32px;
                animation: spinner-dots2 0.6s infinite;
            }
            .spinner-dots div:nth-child(4) {
                left: 56px;
                animation: spinner-dots3 0.6s infinite;
            }
            @keyframes spinner-dots1 {
                0% { transform: scale(0); }
                100% { transform: scale(1); }
            }
            @keyframes spinner-dots3 {
                0% { transform: scale(1); }
                100% { transform: scale(0); }
            }
            @keyframes spinner-dots2 {
                0% { transform: translate(0, 0); }
                100% { transform: translate(24px, 0); }
            }
        `)
                .appendTo('head');
        };
        
        /*
        $.bloquearPantalla = function (msj) {
            $.blockUI({
                message: '' + msj + '',
                css: {
                    border: 'none',
                    padding: '15px',
                    backgroundColor: '#000',
                    '-webkit-border-radius': '10px',
                    '-moz-border-radius': '10px',
                    opacity: .5,
                    color: '#fff',
                    'z-index':" '55555555555555"
                }
            });
        };
        */
        /*Funcion para desbloquear la pantalla*/
        $.desbloquearPantalla = function () {
            $.unblockUI();
        };

        

    }


    /*global define:true */
    if (typeof define === 'function' && define.amd && define.amd.jQuery) {
        define(['jquery'], setup);
    } else {
        setup(jQuery);
    }


})();
