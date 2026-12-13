import "./dom-setup";

import { expect } from "@olton/latte";

import { DefaultCalendar } from "../src/datetimepicker/default_calendar";
import { CalendarOptions } from "../src/datetimepicker/calendar";

// The default locale's edit format is MM/dd/yyyy (no time picker here)
function createCalendar(options: CalendarOptions = {}) {
    const slot = document.createElement("div");
    document.body.appendChild(slot);

    const changed: Date[] = [];
    const calendar = new DefaultCalendar(slot, {
        showDateTimeInput: true,
        onDateChanged: (date) => changed.push(date),
        ...options
    });
    calendar.setDate(new Date(2026, 9, 7));
    calendar.render();

    const input = slot.querySelector(".kdtp-cal-header-input") as HTMLInputElement;
    return { calendar, input, changed, slot };
}

function typeInto(input: HTMLInputElement, value: string) {
    input.value = value;
    const event = document.createEvent("Event");
    event.initEvent("input", true, true);
    input.dispatchEvent(event);
}

describe("DefaultCalendar manual date input", () => {
    it("accepts a typed date when neither minDate nor maxDate is set", () => {
        const { calendar, input, changed } = createCalendar();

        typeInto(input, "10/15/2026");

        expect(input.classList.contains("error")).toBe(false);
        expect(calendar.getDate().getDate()).toBe(15);
        expect(changed.length).toBe(1);
    });

    it("rejects a typed date after maxDate", () => {
        const { calendar, input, changed } = createCalendar({ maxDate: new Date(2026, 9, 10) });

        typeInto(input, "10/15/2026");

        expect(input.classList.contains("error")).toBe(true);
        expect(calendar.getDate().getDate()).toBe(7);
        expect(changed.length).toBe(0);
    });

    it("rejects a typed date before minDate", () => {
        const { calendar, input, changed } = createCalendar({ minDate: new Date(2026, 9, 10) });

        typeInto(input, "10/05/2026");

        expect(input.classList.contains("error")).toBe(true);
        expect(calendar.getDate().getDate()).toBe(7);
        expect(changed.length).toBe(0);
    });

    it("accepts a typed date within minDate and maxDate", () => {
        const { calendar, input } = createCalendar({
            minDate: new Date(2026, 9, 1),
            maxDate: new Date(2026, 9, 31)
        });

        typeInto(input, "10/15/2026");

        expect(input.classList.contains("error")).toBe(false);
        expect(calendar.getDate().getDate()).toBe(15);
    });

    it("accepts a typed time on the maxDate day", () => {
        const { calendar, input, changed } = createCalendar({
            timePickerIsUsed: true,
            maxDate: new Date(2026, 9, 10)
        });

        typeInto(input, "10/10/2026 23:59");

        expect(input.classList.contains("error")).toBe(false);
        expect(calendar.getDate().getDate()).toBe(10);
        expect(calendar.getDate().getHours()).toBe(23);
        expect(changed.length).toBe(1);
    });

    it("rejects midnight of the day after maxDate", () => {
        const { calendar, input, changed } = createCalendar({
            timePickerIsUsed: true,
            maxDate: new Date(2026, 9, 10)
        });

        typeInto(input, "10/11/2026 00:00");

        expect(input.classList.contains("error")).toBe(true);
        expect(calendar.getDate().getDate()).toBe(7);
        expect(changed.length).toBe(0);
    });

    it("keeps the maxDate day selectable and the next day disabled", () => {
        const { slot } = createCalendar({ maxDate: new Date(2026, 9, 10) });

        const day = (n: number) => slot.querySelector(`.kdtp-cal-day[data-date="${n}"]`)!;
        expect(day(10).classList.contains("kdtp-cal-day-disabled")).toBe(false);
        expect(day(11).classList.contains("kdtp-cal-day-disabled")).toBe(true);
    });
});
