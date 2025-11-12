// 日志查看器 JavaScript 功能

// 滚动到顶部
function scrollToTop(element) {
    if (element && element.scrollTop !== undefined) {
        element.scrollTop = 0;
    }
}

// 滚动到底部
function scrollToBottom(element) {
    if (element && element.scrollTop !== undefined) {
        element.scrollTop = element.scrollHeight;
    }
}

// 导出函数到全局作用域
window.scrollToTop = scrollToTop;
window.scrollToBottom = scrollToBottom;