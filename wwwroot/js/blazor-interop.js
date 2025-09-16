// Global functions for Blazor interop
window.alert = window.alert || function(message) { alert(message); };
window.confirm = window.confirm || function(message) { return confirm(message); };
window.prompt = window.prompt || function(message, defaultValue) { return prompt(message, defaultValue); };

// Window size functions
window.getWindowWidth = function() {
    return window.innerWidth;
};

window.getWindowHeight = function() {
    return window.innerHeight;
};

// User agent function
window.getUserAgent = function() {
    return navigator.userAgent;
};

// Scroll functions
window.scrollToTop = function() {
    window.scrollTo({ top: 0, behavior: 'smooth' });
};

window.scrollToBottom = function() {
    window.scrollTo({ top: document.body.scrollHeight, behavior: 'smooth' });
};

// Title change function
window.changeTitle = function(title) {
    document.title = title;
};

// Background color change function
window.changeBackgroundColor = function(color) {
    document.body.style.backgroundColor = color;
};

// Element info function
window.getElementInfo = function(elementId) {
    const element = document.getElementById(elementId);
    if (element) {
        const rect = element.getBoundingClientRect();
        return `Width: ${rect.width}px, Height: ${rect.height}px, Top: ${rect.top}px, Left: ${rect.left}px`;
    }
    return "Element not found";
};

// Animate element function
window.animateElement = function(elementId) {
    const element = document.getElementById(elementId);
    if (element) {
        element.style.transition = 'all 0.5s ease';
        element.style.transform = 'scale(1.1)';
        element.style.backgroundColor = '#007bff';
        element.style.color = 'white';
        
        setTimeout(() => {
            element.style.transform = 'scale(1)';
            element.style.backgroundColor = '#f8f9fa';
            element.style.color = 'black';
        }, 500);
    }
};

window.blazorInterop = {
    // Show browser alert
    showAlert: function (message) {
        alert(message);
    },

    // Show browser confirm dialog
    showConfirm: function (message) {
        return confirm(message);
    },

    // Show browser prompt
    showPrompt: function (message, defaultValue) {
        return prompt(message, defaultValue);
    },

    // Set page title
    setPageTitle: function (title) {
        document.title = title;
    },

    // Get browser info
    getBrowserInfo: function () {
        return {
            userAgent: navigator.userAgent,
            language: navigator.language,
            platform: navigator.platform,
            cookieEnabled: navigator.cookieEnabled,
            onLine: navigator.onLine
        };
    },

    // Local storage operations
    setLocalStorage: function (key, value) {
        localStorage.setItem(key, value);
    },

    getLocalStorage: function (key) {
        return localStorage.getItem(key);
    },

    removeLocalStorage: function (key) {
        localStorage.removeItem(key);
    },

    // Session storage operations
    setSessionStorage: function (key, value) {
        sessionStorage.setItem(key, value);
    },

    getSessionStorage: function (key) {
        return sessionStorage.getItem(key);
    },

    removeSessionStorage: function (key) {
        sessionStorage.removeItem(key);
    },

    // DOM manipulation
    addClass: function (elementId, className) {
        const element = document.getElementById(elementId);
        if (element) {
            element.classList.add(className);
        }
    },

    removeClass: function (elementId, className) {
        const element = document.getElementById(elementId);
        if (element) {
            element.classList.remove(className);
        }
    },

    // Focus element
    focusElement: function (elementId) {
        const element = document.getElementById(elementId);
        if (element) {
            element.focus();
        }
    },

    // Scroll to element
    scrollToElement: function (elementId) {
        const element = document.getElementById(elementId);
        if (element) {
            element.scrollIntoView({ behavior: 'smooth' });
        }
    },

    // Get element dimensions
    getElementDimensions: function (elementId) {
        const element = document.getElementById(elementId);
        if (element) {
            const rect = element.getBoundingClientRect();
            return {
                width: rect.width,
                height: rect.height,
                top: rect.top,
                left: rect.left
            };
        }
        return null;
    }
};
