// ---------- ScrollHelper ---------- //

class ScrollHelper {
    static toTop() {
        window.scrollTo({
            top: 0,
            behavior: 'smooth'
        });
    }

    static toBottom() {
        window.scrollTo({
            top: document.body.scrollHeight,
            behavior: 'smooth'
        });
    }

    static toElement(id) {
        const element = document.getElementById(id);
        if (element) {
            const y = element.getBoundingClientRect().top + window.scrollY - 100;
            window.scrollTo({ top: y, behavior: 'smooth' });
        } else {
            console.error(`ไม่พบองค์ประกอบที่มี id="${id}"`);
        }
    }

}

export default ScrollHelper;

// ---------- ScrollHelper ---------- //
