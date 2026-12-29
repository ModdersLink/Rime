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
	/// DiceUIViewStateNode, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IDiceUIViewStateNode :
		IDataContainer
	{
		/// <remarks>
		/// State: 'DiceUIStateRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { DebugName: "", MachineKey: { Key: 0 }, StateKey: { Key: 0 } } in Glacier.<br/>
		/// </remarks>
		IDiceUIStateRef State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "Node" in Glacier.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubGraphPath: 'DiceUIViewStateSubgraphItem[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IDiceUIViewStateSubgraphItem> SubGraphPath
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PropertyInterface: 'DicePropertyInterface' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Properties: null } in Glacier.<br/>
		/// </remarks>
		IDicePropertyInterface PropertyInterface
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Parent: 'DiceUIViewStateNode' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IDiceUIViewStateNode? Parent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NodeKey: 'DiceUIViewStateNodeKey' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Key: 0 } in Glacier.<br/>
		/// </remarks>
		IDiceUIViewStateNodeKey NodeKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
