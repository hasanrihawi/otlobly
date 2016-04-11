(function () {
    'use strict';

    angular
        .module('app.views')
        .run(appRun);

    appRun.$inject = ['routerHelper', 'access'];
    /* @ngInject */
    function appRun(routerHelper,access) {
        var otherwise = '/';
        routerHelper.configureStates(getStates(access), otherwise);
    }

    function getStates(access) {
        return [
            {
                state: 'restaurants',
                config: {
                    url: '/restaurants',
                    views: {
                        'header': {
                            templateUrl: 'app/layout/header/header.html'
                        },
                        'footer': {
                            templateUrl: 'app/layout/footer/footer.html'
                        },
                        'content@': {
                            templateUrl: 'app/views/restaurants/restaurants.html',
                            controller: 'restaurantsController',
                            controllerAs: 'vm'
                        }
                    },
                    abstract: true,
                    data: {
                        access: access.user
                    }
                }
            },
            {
                state: 'restaurants.profile',
                config: {
                    url: '/profile',
                    views: {
                        'content@': {
                            templateUrl: 'app/views/restaurants/restaurantProfile/restaurantProfile.html',
                            controller: 'restaurantProfileController',
                            controllerAs: 'vm'
                        }
                    }
                }
            },
            {
                state: 'restaurants.profile.information',
                config: {
                    url: '/information',
                    views: {
                        'details': {
                            templateUrl: 'app/views/restaurants/restaurantProfile/profile-about.html',
                            controller: 'restaurantProfileController',
                            controllerAs: 'vm'
                        }
                    },
                    abstract: true,
                    data: {
                        access: access.public
                    }
                }
            }
        ];
    }
})();
