import "./SessionDetails.css"
import { PageLayout } from '../../shared/components/PageLayout/PageLayout'
import { useLocation } from 'react-router-dom';
import { Header } from '../../shared/components/Header/Header';
import { SessionLobby, type SessionDetailsState } from '../../modules/sessionLobby';
import { MOCK_SESSION_DETAILS_STATE } from '../../modules/sessionLobby/mocks/sessionLobbyMocks';
import { Footer } from "../../shared/components/Footer/Footer";

export function SessionDetails() {
  const locationState = useLocation().state as SessionDetailsState | null;
  const isMockData = import.meta.env.DEV && !locationState;
  const sessionState = locationState ?? (
    isMockData ? MOCK_SESSION_DETAILS_STATE : null
  );

  return (
    <div>
      <PageLayout className="sessionDetailsPageLayout">
        <Header
          variant="session"
        />
        {sessionState ? (
          <SessionLobby
            navigationState={sessionState}
            isMockData={isMockData}
          />
        ) : (
          <p role="alert">Не удалось загрузить данные сессии. Откройте её по ссылке-приглашению.</p>
        )}
      </PageLayout>
      <Footer/>
    </div>
  );
}