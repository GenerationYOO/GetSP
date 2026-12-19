import { PageLayout } from '../../shared/components/PageLayout/PageLayout'
import { SurfaceCard } from '../../shared/components/SurfaceCard/SurfaceCard'
import { LoginForm } from '../../modules/login'
import { Header } from '../../shared/components/Header/Header'
import { Footer } from '../../shared/components/Footer/Footer'
import "./Login.css"


export function Login() {
  return (
    <div>
      <PageLayout className="loginPageLayout">
        <Header variant="auth" />
        <SurfaceCard>
          <LoginForm />
        </SurfaceCard>
      </PageLayout>
      <Footer/>
    </div>
  )
}