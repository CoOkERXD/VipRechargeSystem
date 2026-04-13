import Login from '@/views/Login.vue'
import Register from '@/views/Register.vue'
import { createRouter, createWebHashHistory, RouteRecordRaw } from 'vue-router'

const routes: Array<RouteRecordRaw> = [
  {
    path: '/',
    name: 'home',
    redirect: '/login'
  },
  {
    path: '/login',
    name: 'login',
    component: Login
  },
  {
    path: '/register',
    name: 'register',
    component: Register
  },
  {
    path: '/qrcodeconfirm',
    name: 'qrcodeconfirm',
    component: () => import(/* webpackChunkName: "QRCodeConfirm" */ '../views/Card/QRCodeConfirm.vue'),
  },
  {
    path: '/layout',
    name: 'layout',
    // route level code-splitting
    // this generates a separate chunk (about.[hash].js) for this route
    // which is lazy-loaded when the route is visited.
    component: () => import(/* webpackChunkName: "Layout" */ '../views/Layout.vue'),
    children: [
      {
        path: '/index',
        name: 'index',
        component: () => import(/* webpackChunkName: "Index" */ '../views/Index.vue'),
      },
      {
        path: '/vip',
        name: 'vip',
        component: () => import(/* webpackChunkName: "Vip" */ '../views/Vip.vue'),
      },
      {
        path: '/message',
        name: 'message',
        component: () => import(/* webpackChunkName: "Message" */ '../views/Message.vue'),
      },
      {
        path: '/me',
        name: 'me',
        component: () => import(/* webpackChunkName: "Me" */ '../views/Me.vue'),
      },
      {
        path: '/store',
        name: 'store',
        component: () => import(/* webpackChunkName: "StoreBaseMessage" */ '../views/MeDetailPage/StoreBaseMessage.vue'),
      },
      {
        path: '/setting',
        name: 'setting',
        component: () => import(/* webpackChunkName: "Setting" */ '../views/MeDetailPage/Setting.vue'),
      },
      {
        path: '/generatecode',
        name: 'generatecode',
        component: () => import(/* webpackChunkName: "GenerateLicense" */ '../views/MeDetailPage/GenerateLicense.vue'),
      },
      {
        path: '/plan',
        name: 'plan',
        component: () => import(/* webpackChunkName: "Plan" */ '../views/MeDetailPage/AddPlan.vue'),
      },
      {
        path: '/personal',
        name: 'personal',
        component: () => import(/* webpackChunkName: "Personal" */ '../views/MeDetailPage/Personal.vue'),
      },
      {
        path: '/card',
        name: 'cardpay',
        component: () => import(/* webpackChunkName: "CardPay" */ '../views/Card/CardPay.vue'),
      },
      {
        path: '/addcard',
        name: 'addcard',
        component: () => import(/* webpackChunkName: "AddCard" */ '../views/Card/AddCard.vue'),
      },
      {
        path: '/cardwriteoff',
        name: 'cardwriteoff',
        component: () => import(/* webpackChunkName: "CardWriteOff" */ '../views/Card/CardWriteOff.vue'),
      },
      {
        path: '/membercarddetail',
        name: 'membercarddetail',
        component: () => import(/* webpackChunkName: "AddCard" */ '../views/Card/MemberCardDetail.vue'),
      },
      {
        path: '/qrcode',
        name: 'qrcode',
        component: () => import(/* webpackChunkName: "QRCode" */ '../views/Card/QRCode.vue'),
      },
      {
        path: '/chargesuccess',
        name: 'chargesuccess',
        component: () => import(/* webpackChunkName: "ChargeSuccess" */ '../views/Card/ChargeSuccess.vue'),
      },
      {
        path: '/member',
        name: 'member',
        component: () => import(/* webpackChunkName: "AddCard" */ '../views/Member/MemberDetail.vue'),
      },
    ]
  }
]

const router = createRouter({
  history: createWebHashHistory(),
  routes
})

export default router
