(function () {
    'use strict';

    angular
        .module('app.views')
        .run(appRun);

    appRun.$inject = ['routerHelper'];
    /* @ngInject */
    function appRun(routerHelper) {
        var otherwise = '/';
        routerHelper.configureStates(getStates(), otherwise);
    }

    function getStates() {
        return [
            {
                state: 'loginApp',
                config: {
                    url: '/login',
                    views: {
                        'content@': {
                            templateUrl: 'app/views/login/login.html',
                            controller: 'loginController',
                            controllerAs: 'vm'
                        }
                    }
                }
            }
         
        ];
    }
})();
