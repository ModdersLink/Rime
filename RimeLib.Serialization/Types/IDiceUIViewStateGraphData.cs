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
	/// DiceUIViewStateGraphData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceUIViewStateGraphData :
		IDataContainer
	{
		/// <remarks>
		/// States: 'DiceUIViewStateNode[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDiceUIViewStateNode?> States
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Machine: 'DiceUIStateMachineData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceUIStateMachineData? Machine
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphKey: 'DiceUIViewStateGraphKey' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Key: 0 } in Glacier.<br/>
		/// </remarks>
		IDiceUIViewStateGraphKey GraphKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
