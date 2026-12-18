import { PageLayout } from '../../shared/components/PageLayout/PageLayout'
import { SurfaceCard } from '../../shared/components/SurfaceCard/SurfaceCard'
import { Header } from '../../shared/components/Header/Header'
import { RegisterForm } from '../../modules/auth'

export function Register() {
  return (
    <PageLayout>
      <Header variant="auth" />
      <SurfaceCard>
        <RegisterForm />
      </SurfaceCard>
    </PageLayout>
  )
}