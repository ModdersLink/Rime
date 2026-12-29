///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// UITacticsCompData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IUITacticsCompData :
		IUIComponentData
	{
		/// <remarks>
		/// ActiveTargetColorHexString: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string ActiveTargetColorHexString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InactiveTargetColorHexString: 'CString' in DAI.<br/>
		/// Flags: LayoutImmutable in DAI.<br/>
		/// Default: "" in DAI.<br/>
		/// </remarks>
		string InactiveTargetColorHexString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerAITacticsEnableBehavior: 'CharacterBehaviorSetting' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		ICharacterBehaviorSetting? PlayerAITacticsEnableBehavior
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerAITacticsEnableChoice: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint PlayerAITacticsEnableChoice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerAITacticsDisableChoice: 'UInt32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0 in DAI.<br/>
		/// </remarks>
		uint PlayerAITacticsDisableChoice
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerAITacticsBehaviors: 'CharacterBehaviorSetting[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<ICharacterBehaviorSetting?> PlayerAITacticsBehaviors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentlyControlledPlayerLocString: 'LocalizedStringReference' in DAI.<br/>
		/// Flags: Blittable in DAI.<br/>
		/// Default: { StringId: 0 } in DAI.<br/>
		/// </remarks>
		ILocalizedStringReference CurrentlyControlledPlayerLocString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
