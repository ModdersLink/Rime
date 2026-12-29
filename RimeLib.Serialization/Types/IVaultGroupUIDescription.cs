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
	/// VaultGroupUIDescription, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IVaultGroupUIDescription :
		IDataContainer
	{
		/// <summary>
		/// The type of VaultGroupUIDescription.DisplayString, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact.<br/>
		/// string: 'CString' from DAI.<br/>
		/// </remarks>
		public union DisplayStringUnion(ILocalizedStringReference, string);

		/// <remarks>
		/// PlotFlag: 'PlotFlagReference' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { PlotFlagId: { Guid: "00000000-0000-0000-0000-000000000000" } } in Contact, DAI.<br/>
		/// </remarks>
		IPlotFlagReference PlotFlag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerValues: 'UInt32[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<uint> TriggerValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayString: 'LocalizedStringReference' in Contact, 'CString' in DAI.<br/>
		/// Flags: Blittable in Contact, LayoutImmutable in DAI.<br/>
		/// Default: { StringId: 0 } in Contact, "" in DAI.<br/>
		/// </remarks>
		DisplayStringUnion DisplayString
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Arguments: 'PlotFlagReference[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IPlotFlagReference> Arguments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubDescriptions: 'VaultGroupUIDescription[]' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		IList<IVaultGroupUIDescription?> SubDescriptions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
