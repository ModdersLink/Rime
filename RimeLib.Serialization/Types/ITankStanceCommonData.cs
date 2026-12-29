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
	/// TankStanceCommonData, declared in MOHW.
	/// </summary>
	/// <remarks>
	/// Flags: Class in MOHW.<br/>
	/// </remarks>
	public interface ITankStanceCommonData :
		IAsset
	{
		/// <remarks>
		/// KitsAllowsTankStance: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> KitsAllowsTankStance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredKitUnlock: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> RequiredKitUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RequiredPersistenceUnlock: 'DataContainer' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IDataContainer? RequiredPersistenceUnlock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnterTankStanceAction: 'EntryInputActionEnum' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		EntryInputActionEnum EnterTankStanceAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Binding: 'TankStanceBinding' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		ITankStanceBinding Binding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VisorDebris: 'DataContainer[]' in MOHW.<br/>
		/// Flags: none in MOHW.<br/>
		/// </remarks>
		IList<IDataContainer?> VisorDebris
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
