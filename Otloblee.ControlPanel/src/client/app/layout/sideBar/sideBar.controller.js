(function () {
    'use strict';

    angular
        .module('app.layout')
        .controller('sideBarController', sideBarController);

    sideBarController.$inject = ['$scope', 'growlService'];
    /* @ngInject */
    function sideBarController( $scope, growlService) {
        var vm = this;

        activate();
        vm.user = {
            userName: 'Safwat Ghannoum',
            userimage: '',
        }


        function activate() {
        }


    }
})();
