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
	/// VariableRollLeafAsset, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IVariableRollLeafAsset :
		IHierarchySelectionLeafAsset
	{
		/// <remarks>
		/// Rows: 'VariableRollLeafRow[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IVariableRollLeafRow> Rows
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaximumNumberOfRolls: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		int MaximumNumberOfRolls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinimumNumberOfRolls: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		int MinimumNumberOfRolls
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
