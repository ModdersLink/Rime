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
	/// DatabaseId, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IDatabaseId
	{
		/// <summary>
		/// The type of DatabaseId.Id, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from FC25.<br/>
		/// uint: 'UInt32' from FC26.<br/>
		/// </remarks>
		public union IdUnion(int, uint);

		/// <remarks>
		/// Id: 'Int32' in FC25, 'UInt32' in FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// </remarks>
		IdUnion Id
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
