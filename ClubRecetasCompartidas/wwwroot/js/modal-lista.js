// Lista editable (ingredientes, tipos de comida, electrodomésticos...) cuyas líneas se añaden desde un modal.
// Cada línea lleva inputs ocultos "<prefijo>[i].<campo>" para que el binding de la lista funcione al enviar la receta.
//
// config:
//   lista            id del contenedor de las líneas
//   modal            id del modal
//   form             id del form del modal (validado con jquery-validation-unobtrusive)
//   error            id del div del modal donde mostrar errores que no son de DataAnnotations
//   prefijo          nombre de la propiedad lista del modelo (p. ej. "Ingredientes")
//   campos           [{ campo: "FkIngrediente", id: "FkIngrediente" }, ...]: propiedad del modelo y id del input del modal
//   texto            (v) => string; v[campo] = { valor, texto }
//   unico            (opcional) campo que no puede repetirse en la lista
//   mensajeRepetido  (opcional) error si se repite el campo "unico"
function initModalLista(config) {
    const lista = document.getElementById(config.lista);
    const modalEl = document.getElementById(config.modal);
    const form = document.getElementById(config.form);
    const errorEl = document.getElementById(config.error);
    const campos = config.campos.map(c => ({ campo: c.campo, el: document.getElementById(c.id) }));

    // Los name <prefijo>[i].<campo> deben ser consecutivos
    function reindexar() {
        lista.querySelectorAll(".lista-item").forEach((item, i) => {
            item.querySelectorAll("input[data-campo]").forEach(input => {
                input.name = `${config.prefijo}[${i}].${input.dataset.campo}`;
            });
        });
    }

    function leerCampo(el) {
        if (el.tagName === "SELECT") return { valor: el.value, texto: el.selectedOptions[0].text };
        // parseFloat quita ceros sobrantes ("1.50" -> "1.5") en los number
        const texto = el.type === "number" ? String(parseFloat(el.value)) : el.value;
        return { valor: texto, texto };
    }

    function crearItem(valores) {
        const item = document.createElement("span");
        item.className = "badge bg-light text-dark border me-2 mb-2 p-2 lista-item";

        const texto = document.createElement("span");
        texto.textContent = config.texto(valores);
        item.appendChild(texto);

        campos.forEach(({ campo }) => {
            const input = document.createElement("input");
            input.type = "hidden";
            input.dataset.campo = campo;
            input.value = valores[campo].valor;
            item.appendChild(input);
        });

        const quitar = document.createElement("button");
        quitar.type = "button";
        quitar.className = "btn-close ms-2 btn-quitar-item";
        quitar.setAttribute("aria-label", "Quitar");
        item.appendChild(quitar);

        lista.appendChild(item);
        reindexar();
    }

    lista.addEventListener("click", e => {
        const quitar = e.target.closest(".btn-quitar-item");
        if (!quitar) return;
        quitar.closest(".lista-item").remove();
        reindexar();
    });

    form.addEventListener("submit", e => {
        e.preventDefault();
        errorEl.textContent = "";

        // Validación de los DataAnnotations del ViewModel del modal
        if (!$(form).valid()) return;

        const valores = {};
        campos.forEach(({ campo, el }) => { valores[campo] = leerCampo(el); });

        if (config.unico) {
            const repetido = [...lista.querySelectorAll(`input[data-campo='${config.unico}']`)]
                .some(input => input.value === valores[config.unico].valor);
            if (repetido) { errorEl.textContent = config.mensajeRepetido; return; }
        }

        crearItem(valores);
        bootstrap.Modal.getInstance(modalEl).hide();
    });

    // Deja el modal limpio cada vez que se cierra
    modalEl.addEventListener("hidden.bs.modal", () => {
        form.reset();
        $(form).data("validator").resetForm();
        $(form).find("[data-valmsg-for]").empty();
        errorEl.textContent = "";
    });
}
