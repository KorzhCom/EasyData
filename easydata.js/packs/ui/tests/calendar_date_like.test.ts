import { expect } from "@olton/latte";

import { dateLikeToDate } from "../src/datetimepicker/calendar";

function inTimeZone(tz: string, action: () => void) {
    const saved = process.env.TZ;
    process.env.TZ = tz;
    try {
        action();
    }
    finally {
        if (saved === undefined) {
            delete process.env.TZ;
        }
        else {
            process.env.TZ = saved;
        }
    }
}

describe("dateLikeToDate", () => {
    it("reads a yyyy-MM-dd string as that local day west of UTC", () => {
        inTimeZone("America/New_York", () => {
            const date = dateLikeToDate("2026-12-31");

            expect(date.getFullYear()).toBe(2026);
            expect(date.getMonth()).toBe(11);
            expect(date.getDate()).toBe(31);
            expect(date.getHours()).toBe(0);
        });
    });

    it("reads a yyyy-MM-dd string as that local day east of UTC", () => {
        inTimeZone("Asia/Tokyo", () => {
            const date = dateLikeToDate("2026-01-01");

            expect(date.getMonth()).toBe(0);
            expect(date.getDate()).toBe(1);
        });
    });

    it("still parses other date strings", () => {
        const date = dateLikeToDate("December 31, 2026");

        expect(date.getMonth()).toBe(11);
        expect(date.getDate()).toBe(31);
    });

    it("returns null for no bound", () => {
        expect(dateLikeToDate("none")).toBe(null);
        expect(dateLikeToDate(null)).toBe(null);
    });
});
