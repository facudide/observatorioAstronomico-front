function verificarDisponibilidad(equipoId, errorElemento) {
    if (!equipoId) {
        errorElemento.innerText = "";
        actualizarEstadoBoton();
        return;
    }
    fetch("http://obligatoriop3.somee.com/api/Equipo/disponibilidad/" + equipoId)
        .then(function (r) {
            if (!r.ok) throw new Error("Error al consultar la API");
            return r.json();
        })
        .then(function (disponible) {
            errorElemento.innerText = disponible ? "" : "Este equipo no está disponible.";
            actualizarEstadoBoton();
        })
        .catch(function (error) {
            console.error("Error:", error);
        });
}

function actualizarEstadoBoton() {
    const submitBtn = document.querySelector("button[type=submit]");
    const errorTelescopio = document.querySelector("#errorTelescopio").innerText;
    const errorMontura = document.querySelector("#errorMontura").innerText;
    const errorCamara = document.querySelector("#errorCamara").innerText;
    const errorOcular = document.querySelector("#errorOcular").innerText;
    submitBtn.disabled = !!(errorTelescopio || errorMontura || errorCamara || errorOcular);
}

document.querySelector("#TelescopioId").addEventListener("change", function () {
    verificarDisponibilidad(this.value, document.querySelector("#errorTelescopio"));
});

document.querySelector("#MonturaId").addEventListener("change", function () {
    verificarDisponibilidad(this.value, document.querySelector("#errorMontura"));
});

document.querySelector("#camaraSelect").addEventListener("change", function () {
    document.querySelector("#ocularSelect").disabled = this.value !== "";
    if (this.value !== "") document.querySelector("#ocularSelect").value = "";
    verificarDisponibilidad(this.value, document.querySelector("#errorCamara"));
});

document.querySelector("#ocularSelect").addEventListener("change", function () {
    document.querySelector("#camaraSelect").disabled = this.value !== "";
    if (this.value !== "") document.querySelector("#camaraSelect").value = "";
    verificarDisponibilidad(this.value, document.querySelector("#errorOcular"));
});