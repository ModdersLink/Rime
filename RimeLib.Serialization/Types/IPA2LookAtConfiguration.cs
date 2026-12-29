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
	/// PA2LookAtConfiguration, declared in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "PA2LookAtConfiguration" in Contact, DAI, Genesis, PVZGW2, Pamplona, Tunguska, Whiteshark.<br/>
	/// </remarks>
	public interface IPA2LookAtConfiguration :
		ISystemSettings
	{
		/// <remarks>
		/// OnGameStates: 'PA2LookAtGameStateSetting[]' in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IPA2LookAtGameStateSetting?> OnGameStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffGameStates: 'PA2LookAtGameStateSetting[]' in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: none in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IList<IPA2LookAtGameStateSetting?> OffGameStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControllerGameState: 'AntRef' in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAntRef ControllerGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultOnController: 'Int32' in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		int DefaultOnController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffController: 'Int32' in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		int OffController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetGameState: 'AntRef' in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Genesis, Incom, PVZGW2, Pamplona, Tunguska, Walrus, Whiteshark.<br/>
		/// </remarks>
		IAntRef TargetGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SnapToTargetGameState: 'AntRef' in Casablanca, Contact, DAI, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: Blittable in Casablanca, Contact, DAI, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Casablanca, Contact, DAI, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IAntRef SnapToTargetGameState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
