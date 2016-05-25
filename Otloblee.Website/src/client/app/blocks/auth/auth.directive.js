(function () {
    'use strict';

    angular
        .module('blocks.auth')
        .directive('allowed', allowed);

    allowed.$inject = ['common','auth'];

    function allowed(common,auth) {
        var directive = {
            restrict: "A",
            link: linker
        };


        function linker(scope, element, attrs) {
            if (!auth.allowed(attrs.allowed)) {
                element.remove();
            }
        }

        return directive;


    }

})();