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
	/// ChunkFileSettings, declared in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
	/// </remarks>
	public interface IChunkFileSettings :
		ISystemSettings
	{
		/// <remarks>
		/// Collectors: 'ChunkFileCollector[]' in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, PVZGW3, Talladega.<br/>
		/// </remarks>
		IList<IChunkFileCollector?> Collectors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FullCollectors: 'ChunkFileCollector[]' in FC25, FC26, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IChunkFileCollector?> FullCollectors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
