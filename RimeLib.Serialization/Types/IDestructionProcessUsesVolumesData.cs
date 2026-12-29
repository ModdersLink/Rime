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
	/// DestructionProcessUsesVolumesData, declared in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
	/// </remarks>
	public interface IDestructionProcessUsesVolumesData :
		IDestructionProcessData
	{
		/// <summary>
		/// The type of DestructionProcessUsesVolumesData.Volumes, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IDestructionProcessVolumeData&gt;: 'DestructionProcessVolumeData[]' from Beyond, Excalibur, Kingston, Morrison.<br/>
		/// IList&lt;IBaseShapeData?&gt;: 'BaseShapeData[]' from Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union VolumesUnion(IList<IDestructionProcessVolumeData>, IList<IBaseShapeData?>);

		/// <remarks>
		/// Volumes: 'DestructionProcessVolumeData[]' in Beyond, Excalibur, Kingston, Morrison, 'BaseShapeData[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Beyond, Dingo, Dingo_1.0.32.5, Excalibur, FC25, FC26, Glacier, Kingston, Madden25, Madden26, Morrison.<br/>
		/// </remarks>
		VolumesUnion Volumes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
