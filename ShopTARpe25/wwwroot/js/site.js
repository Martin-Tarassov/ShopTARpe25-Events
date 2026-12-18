document.addEventListener("DOMContentLoaded", function () {

    document.body.classList.add("campus-ui");

    const main = document.querySelector("main");

    if (!main) return;

    const path = location.pathname
        .toLowerCase()
        .replace(/\/$/, "");

    const isHome =
        path === "" ||
        path === "/home" ||
        path === "/home/index";

    const isEvents =
        path === "/events" ||
        path === "/events/index";

    // PROJECT BRAND

    const brand = document.querySelector(".navbar-brand");

    if (brand) {
        brand.textContent = "Campus.";
    }

    // EXISTING NAVIGATION

    document.querySelectorAll(".navbar .nav-link").forEach(link => {

        const linkPath = link.pathname
            .toLowerCase()
            .replace(/\/$/, "");

        const homeLink =
            linkPath === "" ||
            linkPath === "/home" ||
            linkPath === "/home/index";

        const active =
            (isHome && homeLink) ||
            path === linkPath ||
            (
                !homeLink &&
                linkPath !== "" &&
                path.startsWith(linkPath + "/")
            );

        if (active) {

            link.classList.add("active");

            link.setAttribute("aria-current", "page");
        }
    });

    // HOME PAGE

    if (isHome) {

        const welcome = main.querySelector(".text-center");

        if (welcome) {

            const heading = welcome.querySelector("h1");

            if (
                heading &&
                heading.textContent.trim().toLowerCase() === "welcome"
            ) {

                welcome.classList.add("campus-hero");

                heading.textContent = "Don't miss out.";

                const description = welcome.querySelector("p");

                if (description) {

                    description.textContent =
                        "Discover school events, register for activities and manage your registrations.";
                }

                const button = document.createElement("a");

                button.href = "/Events";

                button.className = "campus-hero-link";

                button.textContent = "Explore events →";

                welcome.appendChild(button);
            }
        }
    }

    // DATE FORMATTER
    // Uses the real date from the MVC table.

    function formatDateCell(cell) {

        const raw = cell.textContent.trim();

        const timeElement = cell.querySelector("time[datetime]");

        const source = timeElement
            ? timeElement.getAttribute("datetime")
            : raw;

        let year;
        let month;
        let day;

        const iso = source.match(
            /(\d{4})-(\d{2})-(\d{2})/
        );

        const dotted = source.match(
            /(\d{1,2})\.(\d{1,2})\.(\d{4})/
        );

        const slash = source.match(
            /(\d{1,2})\/(\d{1,2})\/(\d{4})/
        );

        if (iso) {

            year = Number(iso[1]);
            month = Number(iso[2]);
            day = Number(iso[3]);

        } else if (dotted) {

            day = Number(dotted[1]);
            month = Number(dotted[2]);
            year = Number(dotted[3]);

        } else if (slash) {

            const first = Number(slash[1]);
            const second = Number(slash[2]);

            year = Number(slash[3]);

            if (first > 12) {

                day = first;
                month = second;

            } else if (second > 12) {

                month = first;
                day = second;

            } else {

                // Keep ambiguous dates unchanged.

                return;
            }

        } else {

            return;
        }

        const parsedDate = new Date(year, month - 1, day);

        if (
            parsedDate.getFullYear() !== year ||
            parsedDate.getMonth() !== month - 1 ||
            parsedDate.getDate() !== day
        ) {
            return;
        }

        const monthName = parsedDate.toLocaleDateString("en", {
            month: "short"
        }).toUpperCase();

        // Preserve the original value for table view.

        const original = document.createElement("span");

        original.className = "event-raw-date";

        while (cell.firstChild) {
            original.appendChild(cell.firstChild);
        }

        cell.appendChild(original);

        const display = document.createElement("div");

        display.className = "event-date-display";

        display.setAttribute("aria-hidden", "true");

        const dayElement = document.createElement("span");

        dayElement.className = "event-day";

        dayElement.textContent = day;

        const monthElement = document.createElement("span");

        monthElement.className = "event-month";

        monthElement.textContent = monthName;

        const yearElement = document.createElement("span");

        yearElement.className = "event-year";

        yearElement.textContent = year;

        display.appendChild(dayElement);
        display.appendChild(monthElement);
        display.appendChild(yearElement);

        const time = raw.match(
            /\b\d{1,2}:\d{2}(?::\d{2})?(?:\s*(AM|PM))?\b/i
        );

        if (time) {

            const timeElement = document.createElement("span");

            timeElement.className = "event-time";

            timeElement.textContent = time[0];

            display.appendChild(timeElement);
        }

        cell.appendChild(display);

        cell.classList.add("event-date-formatted");
    }

    // REAL EVENTS PAGE

    if (isEvents) {

        const heading = main.querySelector("h1, h2");

        const createLink = Array.from(main.querySelectorAll("a"))
            .find(link =>

                ["create", "create new", "create event"]
                    .includes(link.textContent.trim().toLowerCase())
            );

        // Original Create MVC button

        if (heading) {

            const header = document.createElement("div");

            header.className = "event-page-header";

            heading.parentNode.insertBefore(header, heading);

            header.appendChild(heading);

            if (createLink) {

                const oldParent = createLink.parentElement;

                createLink.classList.add("btn", "btn-primary");

                createLink.textContent = "+ Create event";

                header.appendChild(createLink);

                if (
                    oldParent.tagName === "P" &&
                    oldParent.children.length === 0 &&
                    oldParent.textContent.trim() === ""
                ) {

                    oldParent.remove();
                }
            }
        }

        // Existing MVC table

        const table = main.querySelector("table");

        if (!table) return;

        const headers = Array.from(
            table.querySelectorAll("thead th")
        ).map(th => th.textContent.trim());

        const rows = Array.from(
            table.querySelectorAll("tbody tr")
        ).filter(row => row.querySelectorAll("td").length > 1);

        // Style actual fields as ticket cards.

        rows.forEach(row => {

            Array.from(row.cells).forEach((cell, index) => {

                const label = headers[index] || "Actions";

                const name = label.toLowerCase();

                cell.dataset.label = label;

                if (
                    name === "nr" ||
                    name === "nr." ||
                    name === "id" ||
                    name === "#"
                ) {

                    cell.classList.add("event-id");

                } else if (
                    name.includes("title") ||
                    name.includes("name")
                ) {

                    cell.classList.add("event-title");

                } else if (
                    name.includes("location") ||
                    name.includes("place")
                ) {

                    cell.classList.add("event-location");

                } else if (
                    name.includes("date") ||
                    name.includes("start") ||
                    name.includes("time")
                ) {

                    cell.classList.add("event-date");

                    formatDateCell(cell);

                } else if (
                    name.includes("participant") ||
                    name.includes("capacity")
                ) {

                    cell.classList.add("event-capacity");

                } else if (name.includes("action")) {

                    cell.classList.add("event-actions");
                }
            });
        });

        // Search and display options

        const toolbar = document.createElement("div");

        toolbar.className = "event-toolbar";

        const search = document.createElement("input");

        search.type = "search";

        search.className = "form-control event-search";

        search.placeholder = "Search events...";

        search.setAttribute("aria-label", "Search events");

        const counter = document.createElement("span");

        counter.className = "event-counter";

        counter.textContent = rows.length + " events";

        counter.setAttribute("aria-live", "polite");

        const switcher = document.createElement("div");

        switcher.className = "event-switch";

        const cardsButton = document.createElement("button");

        cardsButton.type = "button";

        cardsButton.textContent = "Cards";

        cardsButton.className = "active";

        cardsButton.setAttribute("aria-pressed", "true");

        const tableButton = document.createElement("button");

        tableButton.type = "button";

        tableButton.textContent = "Table";

        tableButton.setAttribute("aria-pressed", "false");

        switcher.appendChild(cardsButton);

        switcher.appendChild(tableButton);

        toolbar.appendChild(search);

        toolbar.appendChild(counter);

        toolbar.appendChild(switcher);

        table.parentNode.insertBefore(toolbar, table);

        // Table wrapper

        const wrapper = document.createElement("div");

        wrapper.className = "event-table-scroll";

        table.parentNode.insertBefore(wrapper, table);

        wrapper.appendChild(table);

        table.classList.add("campus-card-table");

        // Cards / Table view

        function changeView(cards) {

            table.classList.toggle("campus-card-table", cards);

            cardsButton.classList.toggle("active", cards);

            tableButton.classList.toggle("active", !cards);

            cardsButton.setAttribute("aria-pressed", String(cards));

            tableButton.setAttribute("aria-pressed", String(!cards));
        }

        cardsButton.addEventListener("click", function () {

            changeView(true);
        });

        tableButton.addEventListener("click", function () {

            changeView(false);
        });

        // Search actual event records

        search.addEventListener("input", function () {

            const value = search.value.toLowerCase();

            let visible = 0;

            rows.forEach(row => {

                const match = row.textContent
                    .toLowerCase()
                    .includes(value);

                row.hidden = !match;

                if (match) visible++;
            });

            counter.textContent =
                visible + " of " + rows.length + " events";
        });

        // Empty event list

        if (rows.length === 0) {

            const empty = document.createElement("div");

            empty.className = "event-empty";

            empty.innerHTML = `
                <h3>No events yet</h3>

                <p>
                    ${createLink
                    ? "Create your first school event to see it here."
                    : "There are no school events available."}
                </p>
            `;

            if (createLink) {

                const button = document.createElement("a");

                button.href = createLink.href;

                button.className = "btn btn-primary";

                button.textContent = "Create event";

                empty.appendChild(button);
            }

            wrapper.appendChild(empty);
        }
    }

    // ORIGINAL MVC FORMS

    if (path.startsWith("/events/") && !isEvents) {

        main.classList.add("event-form-page");
    }
});