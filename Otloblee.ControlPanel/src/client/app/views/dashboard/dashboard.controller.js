(function () {
    'use strict';

    angular
        .module('app.views')
        .controller('dashboardController', dashboardController);

    dashboardController.$inject = ['$timeout', '$state', '$scope', 'growlService'];
    /* @ngInject */
    function dashboardController($timeout, $state, $scope, growlService) {
        var vm = this;

        activate();


        function activate() {
            growlService.growl('اهلاً وسهلاً بك, لوحة تحكم اطلبلي!', 'inverse')

        }


    }
})();
