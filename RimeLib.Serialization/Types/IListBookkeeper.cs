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
	/// ListBookkeeper, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IListBookkeeper :
		IDataContainer
	{
		/// <remarks>
		/// CacheEntity: 'EcsEntityHandle' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { State: 0 } in FC26.<br/>
		/// </remarks>
		IEcsEntityHandle CacheEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MountEntity: 'EcsEntityHandle' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { State: 0 } in FC26.<br/>
		/// </remarks>
		IEcsEntityHandle MountEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
