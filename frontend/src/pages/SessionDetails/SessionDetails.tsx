import "./SessionDetails.css"
import { PageLayout } from '../../shared/components/PageLayout/PageLayout'
import { SurfaceCard } from '../../shared/components/SurfaceCard/SurfaceCard'
import { useLocation } from 'react-router-dom';
import { Header } from '../../shared/components/Header/Header';
import { SessionLobby, type SessionDetailsState } from '../../modules/sessionLobby';
import { MOCK_SESSION_DETAILS_STATE } from '../../modules/sessionLobby/mocks/sessionLobbyMocks';

export function SessionDetails() {
  const locationState = useLocation().state as SessionDetailsState | null;
  const navigationState = locationState ?? MOCK_SESSION_DETAILS_STATE;

  return (
    <PageLayout>
      <Header />
      <SurfaceCard className="sessionDetailsCard">
        <SessionLobby navigationState={navigationState} />
      </SurfaceCard>
    </PageLayout>
  );
}