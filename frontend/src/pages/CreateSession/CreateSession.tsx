import "./CreateSession.css"
import { PageLayout } from "../../shared/components/PageLayout/PageLayout"
import { SurfaceCard } from "../../shared/components/SurfaceCard/SurfaceCard"
import { CreateSessionForm } from "../../modules/createSession";
import { Header } from "../../shared/components/Header/Header";


export function SessionCreation() {
  return (
    <PageLayout>
      <Header />
      <SurfaceCard className="createSessionCard">
        <CreateSessionForm />
      </SurfaceCard>
    </PageLayout>
  )
}
