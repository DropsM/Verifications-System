// Smooth scrolling for navigation links
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function (e) {
        e.preventDefault();
        const target = document.querySelector(this.getAttribute('href'));
        if (target) {
            target.scrollIntoView({
                behavior: 'smooth',
                block: 'start'
            });
        }
    });
});

// Add animation on scroll for feature cards
const observerOptions = {
    threshold: 0.1,
    rootMargin: '0px 0px -50px 0px'
};

const observer = new IntersectionObserver((entries) => {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            entry.target.style.animation = 'fadeInUp 0.6s ease-out forwards';
        }
    });
}, observerOptions);

document.querySelectorAll('.feature-card').forEach(card => {
    observer.observe(card);
});

// Counter animation for trust metrics
const animateCounters = () => {
    const counters = document.querySelectorAll('.metric-number');
    counters.forEach(counter => {
        const target = counter.textContent;
        const isPercentage = target.includes('%');
        const isPlus = target.includes('+');
        const isTime = target.includes('hr');

        let finalNumber;
        if (isPercentage) {
            finalNumber = parseFloat(target);
        } else if (isPlus) {
            finalNumber = parseInt(target.replace(/[^\d]/g, ''));
        } else if (isTime) {
            finalNumber = parseInt(target);
        } else {
            finalNumber = parseInt(target.replace(/[^\d]/g, ''));
        }

        let current = 0;
        const increment = finalNumber / 50;
        const timer = setInterval(() => {
            current += increment;
            if (current >= finalNumber) {
                current = finalNumber;
                clearInterval(timer);
            }

            if (isPercentage) {
                counter.textContent = current.toFixed(1) + '%';
            } else if (isPlus && finalNumber >= 1000000) {
                counter.textContent = (current / 1000000).toFixed(0) + 'M+';
            } else if (isPlus && finalNumber >= 1000) {
                counter.textContent = (current / 1000).toFixed(0) + 'K+';
            } else if (isPlus) {
                counter.textContent = Math.floor(current) + '+';
            } else if (isTime) {
                counter.textContent = Math.floor(current) + 'hr';
            } else {
                counter.textContent = Math.floor(current).toLocaleString();
            }
        }, 50);
    });
};

// Trigger counter animation when trust section is visible
const trustObserver = new IntersectionObserver((entries) => {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            animateCounters();
            trustObserver.unobserve(entry.target);
        }
    });
}, { threshold: 0.3 });

const trustSection = document.querySelector('.trust-section');
if (trustSection) {
    trustObserver.observe(trustSection);
}
