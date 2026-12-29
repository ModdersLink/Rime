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
	/// UIMorrisonHudCUDLProviderEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IUIMorrisonHudCUDLProviderEntityData :
		IEntityData
	{
		/// <remarks>
		/// FirstFollowerString: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "FirstFollowerCooldownCudlData" in Morrison.<br/>
		/// </remarks>
		string FirstFollowerString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CharacterClasses: 'CudlCharacterClass[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ICudlCharacterClass?> CharacterClasses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondFollowerString: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "SecondFollowerCooldownCudlData" in Morrison.<br/>
		/// </remarks>
		string SecondFollowerString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GenericProviders: 'CudlProvider[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<ICudlProvider?> GenericProviders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FollowerCooldownValue: 'DepletableKey' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { Hash: 0 } in Morrison.<br/>
		/// </remarks>
		IDepletableKey FollowerCooldownValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
