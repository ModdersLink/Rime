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
	/// HeatEscalationTableAsset, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IHeatEscalationTableAsset :
		IAsset
	{
		/// <remarks>
		/// Entries: 'HeatEscalationTableEntry[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IHeatEscalationTableEntry> Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
