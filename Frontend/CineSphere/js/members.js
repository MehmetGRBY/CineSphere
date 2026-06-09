const token = localStorage.getItem("token");
const user = JSON.parse(localStorage.getItem("user"));

const membersList = document.getElementById("membersList");
const adminLink = document.getElementById("adminLink");
const logoutBtn = document.getElementById("logoutBtn");

if (!token || !user) {
    window.location.href = "login.html";
}

if (user.role === "Admin") {
    adminLink.classList.remove("hidden");
}

logoutBtn.addEventListener("click", function () {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    window.location.href = "login.html";
});

async function loadMembers() {
    const usersResponse = await fetch(`${API_BASE_URL}/Users`);
    const users = await usersResponse.json();

    const followingResponse = await fetch(`${API_BASE_URL}/Follows/following/${user.id}`);
    const following = await followingResponse.json();

    const followingIds = following.map(item => item.id);

    membersList.innerHTML = "";

    users
        .filter(member => member.id !== user.id)
        .forEach(member => {
            const isFollowing = followingIds.includes(member.id);

            const card = document.createElement("article");
            card.className = "member-card";

            card.innerHTML = `
                <div>
                    <h3>${member.username}</h3>
                    <p>${member.bio || "Bio eklenmemiş."}</p>
                    <small>${member.role}</small>
                </div>

                <button class="${isFollowing ? "secondary-btn" : ""}" onclick="toggleFollow(${member.id}, ${isFollowing})">
                    ${isFollowing ? "Takipten Çık" : "Takip Et"}
                </button>
            `;

            membersList.appendChild(card);
        });
}

async function toggleFollow(memberId, isFollowing) {
    const endpoint = `${API_BASE_URL}/Follows`;

    await fetch(endpoint, {
        method: isFollowing ? "DELETE" : "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            followerId: user.id,
            followingId: memberId
        })
    });

    loadMembers();
}

loadMembers();