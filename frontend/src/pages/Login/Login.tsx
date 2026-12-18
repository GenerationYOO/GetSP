import { PageLayout } from '../../shared/components/PageLayout/PageLayout'
import { SurfaceCard } from '../../shared/components/SurfaceCard/SurfaceCard'
import { LoginForm } from '../../modules/login'
import { Header } from '../../shared/components/Header/Header'


export function Login() {
  return (
    <PageLayout>
      <Header variant="auth" />
      <SurfaceCard>
        <LoginForm />
      </SurfaceCard>
    </PageLayout>
  )
}