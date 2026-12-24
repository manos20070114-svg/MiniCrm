import { Routes, Route } from 'react-router-dom'
import Layout from './components/Layout.jsx'
import DashboardPage from './pages/DashboardPage.jsx'
import ContactsPage from './pages/ContactsPage.jsx'
import ContactDetailsPage from './pages/ContactDetailsPage.jsx'
import SendNotificationPage from './pages/SendNotificationPage.jsx'
import NotFoundPage from './pages/NotFoundPage.jsx'

// One route per page. Layout draws the sidebar + top bar around every page.
export default function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<DashboardPage />} />
        <Route path="contacts" element={<ContactsPage />} />
        <Route path="contacts/:id" element={<ContactDetailsPage />} />
        <Route path="send" element={<SendNotificationPage />} />
        <Route path="*" element={<NotFoundPage />} />
      </Route>
    </Routes>
  )
}
