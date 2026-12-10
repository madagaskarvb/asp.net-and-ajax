document.addEventListener("DOMContentLoaded", function () {
    // Получаем ID поездки из URL
    const pathParts = window.location.pathname.split('/');
    const tripId = parseInt(pathParts[pathParts.length - 1]);

    // ==========================================
    // 1. ЛОГИКА SIGNALR (Безопасная)
    // ==========================================
    if (!isNaN(tripId) && typeof signalR !== 'undefined') {
        const connection = new signalR.HubConnectionBuilder()
            .withUrl("/hubs/trip")
            .withAutomaticReconnect()
            .build();

                connection.on("PassengerJoined", function (data) {
            // 1. Обновляем счетчик свободных мест
            const seatsCounter = document.getElementById("seats-counter");
            if (seatsCounter) {
                seatsCounter.innerText = data.newSeatsAvailable;
            }
            
            // 2. Показываем всплывающее уведомление
            const successDiv = document.getElementById("ajax-success");
            if (successDiv) {
                successDiv.innerText = `Новый пассажир: ${data.passengerName} забронировал место!`;
                successDiv.classList.remove("d-none");
                setTimeout(() => successDiv.classList.add("d-none"), 5000);
            }

            // 3. ДОБАВЛЯЕМ НОВОГО ПАССАЖИРА В СПИСОК (НОВЫЙ КОД)
            const passengersList = document.getElementById("passengers-list");
            if (passengersList) {
                const newLi = document.createElement("li");
                newLi.innerText = data.passengerName;
                passengersList.appendChild(newLi); // Добавляем строчку в конец списка
            }

            // 4. Обновляем цифру в заголовке "Пассажиры (X)"
            const passengersCount = document.getElementById("passengers-count");
            if (passengersCount) {
                let currentCount = parseInt(passengersCount.innerText) || 0;
                passengersCount.innerText = currentCount + 1;
            }
        });

        connection.start().then(function () {
            connection.invoke("JoinTripGroup", tripId).catch(err => console.error(err));
        }).catch(function (err) {
            console.error(err.toString());
        });

        connection.onreconnected(function () {
            connection.invoke("JoinTripGroup", tripId).catch(err => console.error(err));
        });
    }

    // ==========================================
    // 2. ЛОГИКА AJAX (Бронирование)
    // ==========================================
    const btnBook = document.getElementById("btn-book");
    
    if (btnBook) {
        btnBook.addEventListener("click", async function () {
            console.log("Кнопка нажата, начинаем AJAX..."); // Для отладки
            
            const tripIdAttr = this.getAttribute("data-trip-id");
            
            // ВАЖНО: Проверяем наличие токена
            const csrfMeta = document.querySelector('meta[name="csrf-token"]');
            if (!csrfMeta) {
                alert("Ошибка: На странице нет CSRF токена (meta name='csrf-token')!");
                return;
            }
            const csrfToken = csrfMeta.getAttribute('content');
            
            document.getElementById("ajax-error").classList.add("d-none");
            document.getElementById("ajax-success").classList.add("d-none");
            
            btnBook.disabled = true;
            btnBook.innerText = "Обработка...";

            try {
                const response = await fetch(`/Trips/Details/${tripIdAttr}?handler=Book`, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        "X-CSRF-TOKEN": csrfToken 
                    }
                });

                const data = await response.json();

                if (response.ok && data.success) {
                    document.getElementById("ajax-success").innerText = data.message;
                    document.getElementById("ajax-success").classList.remove("d-none");
                    document.getElementById("seats-counter").innerText = data.newSeatsAvailable;
                    
                    btnBook.classList.replace("btn-primary", "btn-success");
                    btnBook.innerText = "Место забронировано!";
                } else {
                    document.getElementById("ajax-error").innerText = data.message || "Ошибка бронирования";
                    document.getElementById("ajax-error").classList.remove("d-none");
                    btnBook.disabled = false;
                    btnBook.innerText = "Забронировать место";
                }
            } catch (error) {
                console.error("AJAX Error:", error);
                document.getElementById("ajax-error").innerText = "Ошибка соединения с сервером.";
                document.getElementById("ajax-error").classList.remove("d-none");
                btnBook.disabled = false;
                btnBook.innerText = "Забронировать место";
            }
        });
    }
});