let rooms = JSON.parse(localStorage.getItem("rooms")) || [];
let bookings = JSON.parse(localStorage.getItem("bookings")) || [];

function saveRooms() {
    localStorage.setItem("rooms", JSON.stringify(rooms));
}


function updateRoomAvailability() {
    let today = new Date().toISOString().split("T")[0];

    rooms = rooms.map(room => {
        const hasActiveOrFutureBooking = bookings.some(b =>
            b.roomId === room.id &&
            b.status === "Confirmed" &&
            b.checkOut > today
        );

        return {
            ...room,
            availability: hasActiveOrFutureBooking ? "Occupied" : "Available"
        };
    });
    saveRooms();
}



function addRoom() {
    let number = document.getElementById("roomNumber").value;
    let type = document.getElementById("roomType").value;
    let price = document.getElementById("roomPrice").value;

    if (!number || !type || !price) {
        alert("Please fill all fields");
        return;
    }

    rooms.push({
        id: Date.now(),
        number,
        type,
        price,
        availability: "Available"
    });

    saveRooms();
    displayRooms();

    document.getElementById("roomNumber").value = "";
    document.getElementById("roomType").value = "";
    document.getElementById("roomPrice").value = "";
}

function deleteRoom(id) {
    rooms = rooms.filter(room => room.id !== id);
    saveRooms();
    displayRooms();
}


function displayRooms() {
    updateRoomAvailability();

    let table = document.getElementById("roomTable");
    table.innerHTML = "";

    rooms.forEach(room => {
        table.innerHTML += `
            <tr>
                <td>${room.number}</td>
                <td>${room.type}</td>
                <td>${room.price} EGP</td>
                <td>
                    <span class="badge bg-${room.availability === "Available" ? "success" : "danger"}">
                        ${room.availability}
                    </span>
                </td>
                <td>
                    <button class="btn btn-danger btn-sm" onclick="deleteRoom(${room.id})">
                        Delete
                    </button>
                </td>
            </tr>
        `;
    });
}

displayRooms();
