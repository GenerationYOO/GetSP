import { PageLayout } from '../../shared/components/PageLayout/PageLayout'
import { SurfaceCard } from '../../shared/components/SurfaceCard/SurfaceCard'
import { Header } from '../../shared/components/Header/Header'
import { RegisterForm } from '../../modules/auth'
import "./Register.css"
import { Footer } from '../../shared/components/Footer/Footer'

export function Register() {
  return (
    <div>
      <PageLayout className="registerPageLayout">
        <Header variant="auth" />
        <SurfaceCard>
          <RegisterForm />
        </SurfaceCard>
      </PageLayout>
      <Footer/>
    </div>
  )
}