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
	/// IdRandomizerEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IIdRandomizerEntityData :
		IEntityData
	{
		/// <remarks>
		/// InputIds: 'Int32[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<int> InputIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IdRandomizerSplit: 'IdRandomizerSplit' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { Index: 0, Total: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IIdRandomizerSplit IdRandomizerSplit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
