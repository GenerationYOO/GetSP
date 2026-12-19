import "./CreateSession.css"
import { PageLayout } from "../../shared/components/PageLayout/PageLayout"
import { SurfaceCard } from "../../shared/components/SurfaceCard/SurfaceCard"
import { CreateSessionForm } from "../../modules/createSession";
import { Header } from "../../shared/components/Header/Header";
import { Footer } from "../../shared/components/Footer/Footer";


export function SessionCreation() {
  return (
    <div>
      <PageLayout className="createSessionPageLayout">
        <Header />
        <SurfaceCard className="createSessionCard">
          <CreateSessionForm />
        </SurfaceCard>
      </PageLayout>
      <Footer />
    </div>
  )
}
