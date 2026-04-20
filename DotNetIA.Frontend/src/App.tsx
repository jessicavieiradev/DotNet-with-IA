import { useState } from "react";
import TabButton from "./components/TabButton";
import GenerateRecipePage from "./pages/recipe/GenerateRecipePage";
import GenerateImagePage from "./pages/image/GenerateImagePage";
import TalkWithAIPage from "./pages/chat/TalkWithAIPage";

const TABS = [
  { 
    id: "ask-ai", 
    label: "Talk with AI", 
    Component: TalkWithAIPage
  },
  { 
    id: "recipe-generator", 
    label: "Generate Recipes", 
    Component: GenerateRecipePage 
  },
  { 
    id: "image-generator", 
    label: "Generate Images", 
    Component: GenerateImagePage
  },
];

function App() {
  const [activeTabId, setActiveTabId] = useState("ask-ai");

  const activeTab = TABS.find((tab) => tab.id === activeTabId);

  return (
    <div className="App min-h-screen bg-slate-900">
      <nav className="flex justify-center p-4 gap-2">
        {TABS.map((tab) => (
          <TabButton
            key={tab.id}
            label={tab.label}
            isActive={activeTabId === tab.id}
            onClick={() => setActiveTabId(tab.id)}
          />
        ))}
      </nav>

      <main className="p-6">
        {activeTab ? <activeTab.Component /> : <div>Página não encontrada</div>}
      </main>
    </div>
  );
}

export default App;