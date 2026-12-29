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
	/// DiceDebugUIInputFlowSimulationData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IDiceDebugUIInputFlowSimulationData :
		IEntityData
	{
		/// <summary>
		/// The type of DiceDebugUIInputFlowSimulationData.Actions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDiceUIInputFlowAction&gt;: 'DiceUIInputFlowAction[]' from Casablanca, Incom, Kingston, Walrus.<br/>
		/// IList&lt;I_type_0xfb3107e6&gt;: '_type_0xfb3107e6[]' from Glacier.<br/>
		/// </remarks>
		public union ActionsUnion(IList<IDiceUIInputFlowAction>, IList<I_type_0xfb3107e6>);

		/// <remarks>
		/// Realm: 'Realm' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Title: 'CString' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: LayoutImmutable in Casablanca, Incom, Kingston, Walrus, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		string Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Player: 'Int32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 1 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int Player
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Actions: 'DiceUIInputFlowAction[]' in Casablanca, Incom, Kingston, Walrus, '_type_0xfb3107e6[]' in Glacier.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ActionsUnion Actions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceGamePadOnWindows: 'Boolean' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool ForceGamePadOnWindows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
