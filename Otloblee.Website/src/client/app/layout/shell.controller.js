(function () {
    'use strict';

    angular
        .module('app.layout')
        .controller('ShellController', ShellController);

    ShellController.$inject = ['$timeout', '$state', '$scope', 'growlService', 'layoutService', 'cssInjector', '$translate'];
    /* @ngInject */
    function ShellController($timeout, $state, $scope, growlService, layoutService, cssInjector, $translate) {
        var vm = this;
        activate();

        // Detact Mobile Browser
        if (/Android|webOS|iPhone|iPad|iPod|BlackBerry|IEMobile|Opera Mini/i.test(navigator.userAgent)) {
            angular.element('html').addClass('ismobile');
        }
        // By default Sidbars are hidden in boxed layout and in wide layout only the right sidebar is hidden.
        function activate() {



        }


    }
})();
