(function (window, document) {
    'use strict';

    var DURACION_POR_DEFECTO = 4000;

    function cerrar(elemento) {
        if (!elemento.parentNode) return;
        elemento.classList.remove('visible');
        setTimeout(function () {
            if (elemento.parentNode) elemento.parentNode.removeChild(elemento);
        }, 300);
    }

    // tipo: 'exito' | 'error' | 'info'
    function mostrar(mensaje, tipo, duracion) {
        var contenedor = document.getElementById('snackbar-contenedor');
        if (!contenedor) return;

        var item = document.createElement('div');
        item.className = 'snackbar snackbar-' + (tipo || 'info');

        var texto = document.createElement('span');
        texto.textContent = mensaje;

        var boton = document.createElement('button');
        boton.type = 'button';
        boton.className = 'snackbar-cerrar';
        boton.setAttribute('aria-label', 'Cerrar');
        boton.innerHTML = '&times;';
        boton.addEventListener('click', function () { cerrar(item); });

        item.appendChild(texto);
        item.appendChild(boton);
        contenedor.appendChild(item);

        requestAnimationFrame(function () { item.classList.add('visible'); });
        setTimeout(function () { cerrar(item); }, duracion || DURACION_POR_DEFECTO);
    }

    window.Snackbar = { mostrar: mostrar };
})(window, document);
