export function scrollToEntry(id: string): void {
    document.getElementById(id)?.scrollIntoView({ behavior: "smooth", block: "center" });
}
