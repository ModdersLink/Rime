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
	/// CallAndResponseLogicEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface ICallAndResponseLogicEntityData :
		IEntityData
	{
		/// <remarks>
		/// CallAndResponseSelection: 'SelectionParams' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// Default: { Name: "", Weight: 1.0 } in Incom.<br/>
		/// </remarks>
		ISelectionParams CallAndResponseSelection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResponseSelections: 'SelectionParams[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<ISelectionParams> ResponseSelections
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
