mergeInto(LibraryManager.library, {
    CodeWithKernelExitActivity: function () {
        if (window.parent === window) {
            window.location.replace("/");
            return;
        }

        window.parent.postMessage("codewithkernel:exit", window.location.origin);
    }
});
